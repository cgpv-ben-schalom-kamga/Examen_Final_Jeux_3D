using UnityEngine;
using TMPro;

public class Chrono : MonoBehaviour
{
    /// <summary>
    /// Temps ecouler durant le jeu
    /// </summary>
    private float tempsEcoule;

    /// <summary>
    /// Temps limite pour la section
    /// </summary>
    private float tempsLimite;

    /// <summary>
    /// Etat du chrono
    /// </summary>
    private bool actif;


    /// <summary>
    /// Textw pour afficher le chrono
    /// Suggestion du type de la classe par claude IA
    /// </summary>
    [SerializeField, Tooltip("Champ texte pour le chrono")]
    private TextMeshProUGUI texteChrono;

    public float TempsEcoule { get => tempsEcoule; private set => tempsEcoule = value; }

    void Start()
    {
        //Redemarre le chrono a chaque nouvel section
        GestionParcours.Instance.SectionCommencee += DemarrerChrono;

        //lance le chrononpour la section 1
        DemarrerChrono(GestionParcours.Instance.SectionActuelle);
    }

    /// <summary>
    /// on se désabonne de l'événement
    /// </summary>
    private void OnDestroy()
    {
        if (GestionParcours.Instance != null)
            GestionParcours.Instance.SectionCommencee -= DemarrerChrono;
    }

    /// <summary>
    /// Augmente le temps
    /// </summary>
    void Update()
    {
        if (actif)
        {
            TempsEcoule += Time.deltaTime;
            texteChrono.text = TempsEcoule.ToString("F1"); //un chiffre apres la virgule
            if(TempsEcoule > tempsLimite)
                texteChrono.color = Color.red;
        }
    }

    /// <summary>
    /// Demarrer le chrono
    /// </summary>
    /// <param name="section">La section ayant le chrono</param>
    private void DemarrerChrono(DonneesSection section)
    {
        TempsEcoule = 0;
        tempsLimite = section.TempsAlloue;
        actif = true;
        texteChrono.color = Color.white;
    }

 
}
