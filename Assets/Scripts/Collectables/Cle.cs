using UnityEngine;

/// <summary>
/// Clé qui apparaît quand toutes les pièces de la section 1 sont ramassées
/// </summary>
public class Cle : MonoBehaviour
{
    /// <summary>
    /// Rendu visuel de la clé
    /// </summary>
    private MeshRenderer meshRenderer;

    /// <summary>
    /// Collider qui détecte le ramassage de la clé
    /// </summary>
    private Collider colliderCle;

    /// <summary>
    /// Lumière de la clé
    /// </summary>
    private Light lumiere;

    /// <summary>
    /// Événement déclenché quand une clé est ramassée
    /// </summary>
    public event System.Action CleRamassee;

    /// <summary>
    /// Récupère les composants et cache la clé au départ
    /// </summary>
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
    /// S'abonne à l'événement FragmentRamasse
    /// </summary>
    private void Start()
    {
        GestionParcours.Instance.FragmentRamasse += VerifierActivation;
    }

    /// <summary>
    /// Se désabonne de l'événement FragmentRamasse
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
    /// Lance l'événement CleRamassee lorsque
    /// le joueur entre en collision avec la clé
    /// </summary>
    /// <param name="other">Le collider qui entre en contact avec la clé</param>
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