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

    private Rigidbody rigidbody;
    private PlayerInput playerInput;
    private Vector2 deplacement;
    private bool sprintActif;
    private bool estAuSol= true;



    /// <summary>
    /// 
    /// </summary>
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


    /// <summary>
    /// 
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
    /// Appliquer le deplacement du joueur
    /// </summary>
    private void FixedUpdate()
    {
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
            rigidbody.AddForce(direction * vitesseCourse, ForceMode.Acceleration);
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
    /// 
    /// </summary>
    /// <param name="context"></param>
    private void DemanderSaut(InputAction.CallbackContext context)
    {
        if(estAuSol)
            rigidbody.AddForce(Vector3.up * forceDeSaut, ForceMode.VelocityChange);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="collision"></param>
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Surface"))
        {
            estAuSol = true;
        }
    }

    /// <summary>
    /// 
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
    /// 
    /// </summary>
    /// <param name="context"></param>
    private void CommencerSprint(InputAction.CallbackContext context)
    {
        sprintActif = true;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="context"></param>
    private void TerminerSprint(InputAction.CallbackContext context)
    {
        sprintActif = false;
    }

}
