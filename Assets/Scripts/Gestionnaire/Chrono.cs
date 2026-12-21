using UnityEngine;
using TMPro;

/// <summary>
/// Chronomètre de la section et du temps total, qui termine la partie quand le temps maximal est dépassé
/// </summary>
public class Chrono : MonoBehaviour
{
    /// <summary>
    /// Temps maximal pour compléter le jeu, en secondes
    /// </summary>
    [SerializeField, Tooltip("Temps maximal pour compléter le jeu")]
    private float tempsMaximum;
    /// <summary>
    /// Temps écoulé dans la section en cours
    /// </summary>
    private float tempsEcoule;

    /// <summary>
    /// Temps limite pour la section
    /// </summary>
    private float tempsLimite;

    /// <summary>
    /// État du chrono (actif ou arrêté)
    /// </summary>
    private bool actif;

    /// <summary>
    /// Temps total écoulé depuis le début de la partie
    /// </summary>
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

    /// <summary>
    /// S'abonne à l'événement SectionCommencee et démarre le chrono de la section 1
    /// </summary>
    void Start()
    {
        //Redémarre le chrono à chaque nouvelle section
        GestionParcours.Instance.SectionCommencee += DemarrerChrono;

        //Lance le chrono pour la section 1
        DemarrerChrono(GestionParcours.Instance.SectionActuelle);
    }

    /// <summary>
    /// Se désabonne de l'événement SectionCommencee
    /// </summary>
    private void OnDestroy()
    {
        if (GestionParcours.Instance != null)
            GestionParcours.Instance.SectionCommencee -= DemarrerChrono;
    }

    /// <summary>
    /// Augmente le temps, met à jour l'affichage et termine la partie si le temps maximal est dépassé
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

            texteChronoTotal.text ="<B>Temps total : </B>"+ tempsTotal.ToString("F1")+ " s"; //un chiffre après la virgule
            texteChronoSection.text = "<B>Temps section : </B>" + TempsEcoule.ToString("F1")+ " s"; 
            if(TempsEcoule > tempsLimite)
                texteChronoSection.color = Color.red;
        }
    }

    /// <summary>
    /// Démarre le chrono de la section actuelle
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
