using UnityEngine;

/// <summary>
/// Portail qui téléporte le joueur au début de la section suivante
/// </summary>
public class Teleporteur : MonoBehaviour
{
    /// <summary>
    /// Point de départ de la section suivante
    /// </summary>
    [SerializeField, Tooltip("Zone de départ de la section 2")]
    private Transform destination;

    /// <summary>
    /// Données de la section qui commence après le téléporteur
    /// </summary>
    [SerializeField, Tooltip("Section qui commence après le téléporteur")]
    private DonneesSection sectionSuivante;

    /// <summary>
    /// Déplace le joueur vers la section suivante et la démarre
    /// </summary>
    /// <param name="other">Le collider qui entre dans le téléporteur</param>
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
