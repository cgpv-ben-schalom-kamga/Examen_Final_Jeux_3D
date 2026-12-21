using UnityEngine;

/// <summary>
/// Clé qui apparaît quand toutes les pièces de la section 1 sont ramassées
/// </summary>
public class Cle : MonoBehaviour
{
    private MeshRenderer meshRenderer;
    private Collider colliderCle;

    /// <summary>
    /// Lumiere de la cle
    /// </summary>
    private Light lumiere;

    /// <summary>
    /// Événement déclenché quand une clé est ramassée
    /// </summary>
    public event System.Action CleRamassee;

    private void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        colliderCle = GetComponent<Collider>();
        lumiere = GetComponentInChildren<Light>();
        meshRenderer.enabled = false;
        colliderCle.enabled = false;
        lumiere.enabled = false;
    }

    /// <summary>
    /// on s'abonne à l'évènement FragmentRamasse
    /// </summary>
    private void Start()
    {
        GestionParcours.Instance.FragmentRamasse += VerifierActivation;
    }

    /// <summary>
    /// on se désabonne de l'événement
    /// </summary>
    private void OnDestroy()
    {
        if(GestionParcours.Instance!=null)
            GestionParcours.Instance.FragmentRamasse -= VerifierActivation;
    }

    /// <summary>
    /// Rend la clé visible si tous les fragments sont ramassés
    /// </summary>
    private void VerifierActivation(int fragmentsRamasses)
    {
        if (GestionParcours.Instance.TousFragmentsRamasses())
        {
            meshRenderer.enabled = true;
            colliderCle.enabled = true;
            lumiere.enabled = true;
        }
    }

    /// <summary>
    /// Lancer L'evenement CleRamassee lorsque 
    /// le joueur entre en collision avec la clé
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            CleRamassee?.Invoke();
            GestionParcours.Instance.FragmentRamasse -= VerifierActivation;
            gameObject.SetActive(false);
        }
    }
}