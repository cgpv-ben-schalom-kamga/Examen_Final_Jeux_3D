using UnityEngine;
using UnityEngine.InputSystem;

public class DeplacementJoueur : MonoBehaviour
{

    [SerializeField, Tooltip("Vitesse de deplacement normal du joueur")]
    private float vitesseDeplacement = 2f;

    [SerializeField, Tooltip("Vitesse de course du joueur")]
    private float vitesseCourse = 8f;

    [SerializeField, Tooltip("Force standard du saut du  joueur")]
    private float forceDeSaut = 3f;

    [SerializeField, Tooltip("Vitesse de rotation du joueur")]
    private float vitesseRotation = 2f;

    [SerializeField, Tooltip("Position et orientation de la camera dans la scene")]
    private Transform camera;

    [SerializeField, Tooltip("Apparence du joueur")]
    private Renderer apparence;

    private Rigidbody rigidbody;
    private PlayerInput playerInput;
    private Vector2 deplacement;
    private bool sprintActif;
    private bool estAuSol= true;

    private EtatJoueur etatActuel =  new EtatNormal();
    private EtatJoueur etatPrecedent;

    /// <summary>
    /// Permet de savoir si le joueur a touché un obstacle
    /// </summary>
    private bool estTouche;

    public bool EstTouche { get => estTouche; set => estTouche = value; }

    private bool peutBouger = true;

    public bool PeutBouger { get => peutBouger; set => peutBouger = value; }
    public Renderer Apparence { get => apparence; set => apparence = value; }
    
    private bool invincibiliteRamasser = false;
    public bool InvincibiliteRamassee { get => invincibiliteRamasser; set => invincibiliteRamasser = value; }


    private void Awake()
    {
        rigidbody = GetComponent<Rigidbody>();
        playerInput = GetComponent<PlayerInput>();
    }

    /// <summary>
    /// Abonne aux controles du joueur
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
    /// Lier la machine a etat au joueur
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
    /// Appliquer le deplacement du joueur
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
    /// Commencer le deplacement du joueur
    /// </summary>
    /// <param name="context">Information du callback de l'action</param>
    private void CommencerDeplacement(InputAction.CallbackContext context)
    {
        deplacement = context.ReadValue<Vector2>();
    }

    /// <summary>
    /// Terminer le deplacement du joueur
    /// </summary>
    /// <param name="context">Information du callback de l'action</param>
    private void TerminerDeplacement(InputAction.CallbackContext context)
    {
        deplacement = Vector2.zero;
    }

    /// <summary>
    /// Gerer le deplacement du joueur en fonction de l'input du joueur
    /// </summary>
    private void Deplacer()
    {
        Vector3 devantCamera = camera.forward;
        devantCamera.y = 0;
        devantCamera = devantCamera.normalized;
        Vector3 droiteCamera = camera.right;
        droiteCamera.y = 0;
        droiteCamera = droiteCamera.normalized;

        Vector3 direction = ((devantCamera * deplacement.y) + (droiteCamera * deplacement.x)).normalized;

        if (direction == Vector3.zero) return;

        if (sprintActif)
        {
            //Source: https://docs.unity.com/en-us/engine/6000.0/script-reference/unityengine/rigidbody/linearvelocity
            Vector3 nouvelleVitesse = direction * vitesseCourse;
            rigidbody.linearVelocity = new Vector3(nouvelleVitesse.x, rigidbody.linearVelocity.y, nouvelleVitesse.z);
        }
        else
        {
            //Source: https://docs.unity.com/en-us/engine/6000.0/script-reference/unityengine/rigidbody/linearvelocity
            Vector3 nouvelleVitesse = direction * vitesseDeplacement;
            rigidbody.linearVelocity = new Vector3(nouvelleVitesse.x, rigidbody.linearVelocity.y, nouvelleVitesse.z);
        }

        Quaternion rotationCible = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, rotationCible, vitesseRotation * Time.fixedDeltaTime);
    }

    /// <summary>
    /// Gestion du saut du joueur
    /// </summary>
    /// <param name="context"></param>
    private void DemanderSaut(InputAction.CallbackContext context)
    {
        if (!peutBouger)
            return;

        if(estAuSol)
            rigidbody.AddForce(Vector3.up * forceDeSaut, ForceMode.VelocityChange);
    }

    /// <summary>
    /// Gestion de l'etat du joueur en fonction de l'élément
    /// avec le quel il est en collision
    /// </summary>
    /// <param name="collision"></param>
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
    /// Dction d'une fin de collision entre le joueur et la surface
    /// </summary>
    /// <param name="collision"></param>
    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Surface"))
        {
            estAuSol = false;
        }
    }

    /// <summary>
    /// Commencer le sprint du joueur
    /// </summary>
    /// <param name="context"></param>
    private void CommencerSprint(InputAction.CallbackContext context)
    {
        sprintActif = true;
    }

    /// <summary>
    /// Arreter le sprint du joueur
    /// </summary>
    /// <param name="context"></param>
    private void TerminerSprint(InputAction.CallbackContext context)
    {
        sprintActif = false;
    }

}
