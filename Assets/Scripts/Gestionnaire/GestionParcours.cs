using System.Collections;
using TMPro;
using UnityEngine;

/// <summary>
/// Gestionnaire du parcours : sections, pièces ramassées, décompte de départ et fin de partie
/// </summary>
public class GestionParcours : MonoBehaviour
{
    public static GestionParcours Instance { get; private set; }

    /// <summary>
    /// Données de la section en cours
    /// </summary>
    [SerializeField, Tooltip("Données sur la section courante")]
    private DonneesSection donneesSection;

    /// <summary>
    /// Texte affiché sur l'écran de fin
    /// </summary>
    [SerializeField, Tooltip("Texte affiché sur l'écran de fin")]
    private TextMeshProUGUI texteEcranFin;

    /// <summary>
    /// Texte du décompte avant le début du jeu
    /// </summary>
    [SerializeField, Tooltip("Décompte avant le début du jeu")]
    private TextMeshProUGUI texteCompteurDepart;

    /// <summary>
    /// Écran affiché à la fin de la partie
    /// </summary>
    [SerializeField, Tooltip("Écran de fin de partie")]
    private GameObject ecranDeFin;

    /// <summary>
    /// Le joueur, bloqué pendant le décompte et à la fin de la partie
    /// </summary>
    [SerializeField, Tooltip("Le joueur")]
    private DeplacementJoueur joueur;

    /// <summary>
    /// Chrono de la partie
    /// </summary>
    private Chrono chrono;

    /// <summary>
    /// Nombre de pièces ramassées dans la section en cours
    /// </summary>
    private int fragmentsRamasses;

    /// <summary>
    /// Pointage total du joueur
    /// </summary>
    private int pointage;

    public DonneesSection SectionActuelle { get => donneesSection; }

    /// <summary>
    /// Événement déclenché quand un fragment est ramassé
    /// </summary>
    public event System.Action<int> FragmentRamasse;

    /// <summary>
    /// Événement déclenché quand une nouvelle section commence
    /// </summary>
    public event System.Action<DonneesSection> SectionCommencee;

    /// <summary>
    /// Initialise l'instance unique et récupère le chrono
    /// </summary>
    private void Awake()
    {
        Instance = this;
        chrono = GetComponent<Chrono>();    
    }

    /// <summary>
    /// Lance le décompte avant le début du jeu
    /// </summary>
    private void Start()
    {
        StartCoroutine(DecompteAvantDebut());
    }

    /// <summary>
    /// Appelé par un collectable quand le joueur le ramasse
    /// </summary>
    public void RamasserFragment(int valeur)
    {
        fragmentsRamasses++;
        pointage += valeur;
        FragmentRamasse?.Invoke(fragmentsRamasses);
    }

    /// <summary>
    /// Vérifie si tous les fragments sont collectés
    /// </summary>
    public bool TousFragmentsRamasses()
    {
        return fragmentsRamasses >= donneesSection.NombreFragment;
    }


    /// <summary>
    /// Démarre une nouvelle section et prévient les abonnés
    /// </summary>
    /// <param name="section">Données de la section qui commence</param>
    public void CommencerSection(DonneesSection section)
    {
        donneesSection = section;
        fragmentsRamasses = 0;
        SectionCommencee?.Invoke(section);
    }

    /// <summary>
    /// Affiche l'écran de fin et bloque le joueur
    /// </summary>
    /// <param name="message">Le message à afficher</param>
    public void TerminerPartie(string message)
    {
        ecranDeFin.SetActive(true);
        joueur.PeutBouger = false;
        chrono.enabled = false;
        texteEcranFin.text = message + "\nPointage : " + pointage;
    }

    /// <summary>
    /// Décompte de 3 secondes avant le début du jeu, puis débloque le joueur et le chrono
    /// </summary>
    /// <returns>L'énumérateur utilisé par la coroutine</returns>
    private IEnumerator DecompteAvantDebut()
    {
        joueur.PeutBouger = false;
        chrono.enabled = false;
        for(int i = 3; i>0; i--)
        {
            texteCompteurDepart.text = i.ToString();
            yield return new WaitForSeconds(1);
        }
        texteCompteurDepart.text = "Go";
        joueur.PeutBouger = true;
        chrono.enabled = true;
        yield return new WaitForSeconds(1);
        //Désactiver le champ : suggestion de Claude IA
        texteCompteurDepart.gameObject.SetActive(false);
    }
}
