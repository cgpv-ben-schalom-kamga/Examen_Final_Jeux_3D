using UnityEngine;

/// <summary>
/// Pièce à ramasser qui peut changer de position à intervalle régulier
/// </summary>
public class Piece : MonoBehaviour
{
    /// <summary>
    /// Données de configuration de la pièce (valeur et intervalle de déplacement)
    /// </summary>
    [SerializeField, Tooltip("Données du collectable")]
    private DonneesCollectable donnees;

    /// <summary>
    /// Positions possibles de la pièce dans la scène
    /// </summary>
    [SerializeField, Tooltip("Positions possibles dans la scène")]
    private Transform[] points;

    /// <summary>
    /// Temps écoulé depuis le dernier déplacement de la pièce
    /// </summary>
    private float chrono;

    /// <summary>
    /// Index de la position actuelle de la pièce
    /// </summary>
    private int indexActuel;

    /// <summary>
    /// Déplace la pièce à intervalle régulier
    /// Code partiellement généré par : Claude (Anthropic). Opus 4.6 (3 décembre 2026) [Modèle de langage]. https://claude.ai
    /// </summary>
    private void Update()
    {
        if(points.Length == 0) return;

        chrono += Time.deltaTime;
        if (chrono >= donnees.IntervalleDeplacement)
        {
            int nouvelIndex;
            do
            {
                nouvelIndex = Random.Range(0, points.Length);
            } while (nouvelIndex == indexActuel && points.Length > 1);

            indexActuel = nouvelIndex;
            transform.position = points[indexActuel].position;
            chrono = 0f;
        }
    }

    /// <summary>
    /// Détecte la collision entre le joueur et le collectable
    /// </summary>
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GestionParcours.Instance.RamasserFragment(donnees.Valeur);
            other.GetComponent<AudioSource>().Play();
            gameObject.SetActive(false);
        }
    }
}