using UnityEngine;
using TMPro;

public class Chrono : MonoBehaviour
{
    [SerializeField, Tooltip("Temps maximal pour completer le jeu")]
    private float tempsMaximum;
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
    /// Source pour les balises dans le texte: Unity Technologies. (s. d.). Rich text. TextMesh Pro 4.0. https://docs.unity3d.com/Packages/com.unity.textmeshpro@4.0/manual/RichText.html
    /// </summary>
    void Update()
    {
        if (actif)
        {
            TempsEcoule += Time.deltaTime;
            tempsTotal += Time.deltaTime;

            if(tempsTotal > tempsMaximum)
            {
                actif = false;
                GestionParcours.Instance.TerminerPartie("Temps écoulé.");
            }

            texteChronoTotal.text ="<B>Temps total : </B>"+ tempsTotal.ToString("F1")+ " s"; //un chiffre apres la virgule
            texteChronoSection.text = "<B>Temps section : </B>" + TempsEcoule.ToString("F1")+ " s"; 
            if(TempsEcoule > tempsLimite)
                texteChronoSection.color = Color.red;
        }
    }

    /// <summary>
    /// Demarrer le chrono de la section actuelle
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
