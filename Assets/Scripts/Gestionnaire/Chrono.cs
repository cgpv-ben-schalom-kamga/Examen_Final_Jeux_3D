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

    private float tempsTotal;


    /// <summary>
    /// Texte pour afficher le chrono de chaque section
    /// </summary>
    [SerializeField, Tooltip("Champ texte pour le chrono par section")]
    private TextMeshProUGUI texteChronoSection;

    /// <summary>
    /// Texte pour afficher le chrono total du joueur
    /// </summary>
    [SerializeField, Tooltip("Champ texte pour le chrono total du joueur")]
    private TextMeshProUGUI texteChronoTotal;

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
            tempsTotal += Time.deltaTime;
            texteChronoTotal.text = tempsTotal.ToString("F1"); //un chiffre apres la virgule
            texteChronoSection.text = TempsEcoule.ToString("F1"); //un chiffre apres la virgule
            if(TempsEcoule > tempsLimite)
                texteChronoSection.color = Color.red;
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
        texteChronoSection.color = Color.white;
    }

 
}
