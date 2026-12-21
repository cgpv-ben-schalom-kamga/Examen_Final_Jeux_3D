using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Déplacement, saut et sprint du joueur avec le New Input System, et gestion de sa machine à états
/// </summary>
public class DeplacementJoueur : MonoBehaviour
{

    /// <summary>
    /// Vitesse de déplacement normale du joueur
    /// </summary>
    [SerializeField, Tooltip("Vitesse de déplacement normale du joueur")]
    private float vitesseDeplacement = 2f;

    /// <summary>
    /// Vitesse de course du joueur
    /// </summary>
    [SerializeField, Tooltip("Vitesse de course du joueur")]
    private float vitesseCourse = 8f;

    /// <summary>
    /// Force du saut du joueur
    /// </summary>
    [SerializeField, Tooltip("Force standard du saut du joueur")]
    private float forceDeSaut = 3f;

    /// <summary>
    /// Vitesse de rotation du joueur vers sa direction de déplacement
    /// </summary>
    [SerializeField, Tooltip("Vitesse de rotation du joueur")]
    private float vitesseRotation = 2f;

    /// <summary>
    /// Caméra qui sert de référence pour la direction du déplacement
    /// </summary>
    [SerializeField, Tooltip("Position et orientation de la caméra dans la scène")]
    private Transform cameraJoueur;

    /// <summary>
    /// Rendu du joueur, utilisé pour le faire clignoter quand il est étourdi
    /// </summary>
    [SerializeField, Tooltip("Apparence du joueur")]
    private Renderer apparence;

    /// <summary>
    /// Rigidbody du joueur
    /// </summary>
    private Rigidbody corpsRigide;

    /// <summary>
    /// Composant qui reçoit les contrôles du joueur
    /// </summary>
    private PlayerInput playerInput;

    /// <summary>
    /// Direction de déplacement lue dans les contrôles
    /// </summary>
    private Vector2 deplacement;

    /// <summary>
    /// Indique si le joueur est en train de sprinter
    /// </summary>
    private bool sprintActif;

    /// <summary>
    /// Indique si le joueur touche une surface et peut sauter
    /// </summary>
    private bool estAuSol= true;

    /// <summary>
    /// État actuel du joueur dans la machine à états
    /// </summary>
    private EtatJoueur etatActuel =  new EtatNormal();

    /// <summary>
    /// État du joueur à la frame précédente
    /// </summary>
    private EtatJoueur etatPrecedent;

    /// <summary>
    /// Permet de savoir si le joueur a touché un obstacle
    /// </summary>
    private bool estTouche;

    public bool EstTouche { get => estTouche; set => estTouche = value; }

    /// <summary>
    /// Indique si le joueur a le droit de bouger
    /// </summary>
    private bool peutBouger = true;

    public bool PeutBouger { get => peutBouger; set => peutBouger = value; }
    public Renderer Apparence { get => apparence; set => apparence = value; }

    /// <summary>
    /// Indique si le joueur vient de ramasser le booster d'invincibilité
    /// </summary>
    private bool invincibiliteRamasser = false;
    public bool InvincibiliteRamassee { get => invincibiliteRamasser; set => invincibiliteRamasser = value; }


    /// <summary>
    /// Récupère le Rigidbody et le PlayerInput du joueur
    /// </summary>
    private void Awake()
    {
        corpsRigide = GetComponent<Rigidbody>();
        playerInput = GetComponent<PlayerInput>();
    }

    /// <summary>
    /// S'abonne aux contrôles du joueur
    /// </summary>
    private void Start()
    {
        InputAction actionDeplacement = playerInput.actions.FindAction("Player/Deplacer");
        actionDeplacement.performed += CommencerDeplacement;
        actionDeplacement.canceled += TerminerDeplacement;

        InputAction actionSaut = playerInput.actions.FindAction("Player/Sauter");
        actionSaut.performed += DemanderSaut;

        InputAction actionSprint = playerInput.actions.FindAction("Player/Courrir");
        actionSprint.started += CommencerSprint;
        actionSprint.canceled += TerminerSprint;
    }

    /// <summary>
    /// Se désabonne des contrôles du joueur
    /// </summary>
    private void OnDestroy()
    {
        if (playerInput == null) { return; }

        InputAction actionDeplacement = playerInput.actions.FindAction("Player/Deplacer");
        actionDeplacement.performed -= CommencerDeplacement;
        actionDeplacement.canceled -= TerminerDeplacement;

        InputAction actionSaut = playerInput.actions.FindAction("Player/Sauter");
        actionSaut.performed -= DemanderSaut;

        InputAction actionSprint = playerInput.actions.FindAction("Player/Courrir");
        actionSprint.started -= CommencerSprint;
        actionSprint.canceled -= TerminerSprint;
    }

    /// <summary>
    /// Exécute la machine à états du joueur à chaque frame
    /// Inspiré de : Ouellet, A. (2026). Machine à états. 420-5A4-VI Jeux 3D. https://cours-alexandre-ouellet.github.io/jeux-3d/programmer/machine-etats/
    /// </summary>
    private void Update()
    {
        if (etatActuel!= etatPrecedent)
        {
            etatActuel.OnEntrer(this);
        }
        EtatJoueur etatSuivant = etatActuel.OnExecuter(this);

        if(etatSuivant!= etatActuel)
        {
            etatActuel.OnSortir(this);    
        }
        etatPrecedent = etatActuel;
        etatActuel = etatSuivant;
    }

    /// <summary>
    /// Applique le déplacement du joueur s'il peut bouger
    /// </summary>
    private void FixedUpdate()
    {
        if (!peutBouger)
        {
            return;
        }
        Deplacer();
    }

    /// <summary>
    /// Commence le déplacement du joueur
    /// </summary>
    /// <param name="context">Information du callback de l'action</param>
    private void CommencerDeplacement(InputAction.CallbackContext context)
    {
        deplacement = context.ReadValue<Vector2>();
    }

    /// <summary>
    /// Termine le déplacement du joueur
    /// </summary>
    /// <param name="context">Information du callback de l'action</param>
    private void TerminerDeplacement(InputAction.CallbackContext context)
    {
        deplacement = Vector2.zero;
    }

    /// <summary>
    /// Gère le déplacement et la rotation du joueur selon ses contrôles et la caméra
    /// </summary>
    private void Deplacer()
    {
        Vector3 devantCamera = cameraJoueur.forward;
        devantCamera.y = 0;
        devantCamera = devantCamera.normalized;
        Vector3 droiteCamera = cameraJoueur.right;
        droiteCamera.y = 0;
        droiteCamera = droiteCamera.normalized;

        Vector3 direction = ((devantCamera * deplacement.y) + (droiteCamera * deplacement.x)).normalized;

        if (direction == Vector3.zero) return;

        if (sprintActif)
        {
            //Source : https://docs.unity.com/en-us/engine/6000.0/script-reference/unityengine/rigidbody/linearvelocity
            Vector3 nouvelleVitesse = direction * vitesseCourse;
            corpsRigide.linearVelocity = new Vector3(nouvelleVitesse.x, corpsRigide.linearVelocity.y, nouvelleVitesse.z);
        }
        else
        {
            //Source : https://docs.unity.com/en-us/engine/6000.0/script-reference/unityengine/rigidbody/linearvelocity
            Vector3 nouvelleVitesse = direction * vitesseDeplacement;
            corpsRigide.linearVelocity = new Vector3(nouvelleVitesse.x, corpsRigide.linearVelocity.y, nouvelleVitesse.z);
        }

        Quaternion rotationCible = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, rotationCible, vitesseRotation * Time.fixedDeltaTime);
    }

    /// <summary>
    /// Fait sauter le joueur s'il est au sol et peut bouger
    /// </summary>
    /// <param name="context">Information du callback de l'action</param>
    private void DemanderSaut(InputAction.CallbackContext context)
    {
        if (!peutBouger)
            return;

        if(estAuSol)
            corpsRigide.AddForce(Vector3.up * forceDeSaut, ForceMode.VelocityChange);
    }

    /// <summary>
    /// Met à jour l'état du joueur selon l'élément
    /// avec lequel il entre en collision
    /// </summary>
    /// <param name="collision">Information sur la collision avec l'élément touché</param>
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Surface"))
        {
            estAuSol = true;
        }

        if (collision.gameObject.CompareTag("Obstacle"))
        {
            EstTouche = true;
        }
    }

    /// <summary>
    /// Détecte la fin du contact entre le joueur et une surface
    /// </summary>
    /// <param name="collision">Information sur la collision qui se termine</param>
    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Surface"))
        {
            estAuSol = false;
        }
    }

    /// <summary>
    /// Commence le sprint du joueur
    /// </summary>
    /// <param name="context">Information du callback de l'action</param>
    private void CommencerSprint(InputAction.CallbackContext context)
    {
        sprintActif = true;
    }

    /// <summary>
    /// Arrête le sprint du joueur
    /// </summary>
    /// <param name="context">Information du callback de l'action</param>
    private void TerminerSprint(InputAction.CallbackContext context)
    {
        sprintActif = false;
    }

}
