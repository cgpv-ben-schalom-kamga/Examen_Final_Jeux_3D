using UnityEngine;


public class Piece : MonoBehaviour
{
    [SerializeField, Tooltip("Données du collectable")]
    private DonneesCollectable donnees;

    [SerializeField, Tooltip("Positions possibles dans la scène")]
    private Transform[] points;

    private float chrono;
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