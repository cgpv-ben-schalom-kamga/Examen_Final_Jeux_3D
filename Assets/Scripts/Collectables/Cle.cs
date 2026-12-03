using UnityEngine;


public class Cle : MonoBehaviour
{
    private MeshRenderer meshRenderer;
    private Collider collider;

    private void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        collider = GetComponent<Collider>();
        meshRenderer.enabled = false;
        collider.enabled = false;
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
        GestionParcours.Instance.FragmentRamasse -= VerifierActivation;
    }

    /// <summary>
    /// Rend la clé visible si tous les fragments sont ramassés
    /// </summary>
    private void VerifierActivation(int fragmentsRamasses)
    {
        if (GestionParcours.Instance.TousFragmentsRamasses())
        {
            gameObject.GetComponent<MeshRenderer>().enabled = true;
            gameObject.GetComponent<Collider>().enabled = true;
        }
    }
}