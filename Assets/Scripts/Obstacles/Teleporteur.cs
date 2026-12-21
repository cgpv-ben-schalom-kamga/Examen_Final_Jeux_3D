using UnityEngine;

public class Teleporteur : MonoBehaviour
{
    [SerializeField, Tooltip("Zone de départ de la section 2")]
    private Transform destination;

    [SerializeField, Tooltip("Section qui commence après le téléporteur")]
    private DonneesSection sectionSuivante;

    /// <summary>
    /// Deplacer le joueur wntre les sections 
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Rigidbody rigidbodyJoueur = other.GetComponent<Rigidbody>();
            rigidbodyJoueur.position = destination.position;
            rigidbodyJoueur.linearVelocity = Vector3.zero;
            GestionParcours.Instance.CommencerSection(sectionSuivante);
        }
    }
}
