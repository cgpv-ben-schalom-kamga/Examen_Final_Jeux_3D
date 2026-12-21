using System.Collections;
using TMPro;
using UnityEngine;

public class GestionParcours : MonoBehaviour
{
    public static GestionParcours Instance { get; private set; }

    [SerializeField, Tooltip("Données sur la section courante")]
    private DonneesSection donneesSection;

    [SerializeField, Tooltip("Texte afficher sur l'ecran de fin")]
    private TextMeshProUGUI texteEcranFin;

    [SerializeField, Tooltip("Décompte avant le debut du jeu")]
    private TextMeshProUGUI texteCompteurDepart;

    [SerializeField, Tooltip("Écran de fin de partie")]
    private GameObject ecranDeFin;

    [SerializeField, Tooltip("Le joueur")]
    private DeplacementJoueur joueur;

    private Chrono chrono;

    private int fragmentsRamasses;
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
    /// 
    /// </summary>
    private void Awake()
    {
        Instance = this;
        chrono = GetComponent<Chrono>();    
    }

    /// <summary>
    /// 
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
    /// Demarre une nouvelle secrtion et previent les abonnées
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
    /// Decompte de 3 avant le debut du jeu
    /// </summary>
    /// <returns></returns>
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
        //desactiver le champ: suggestion de Claude IA
        texteCompteurDepart.gameObject.SetActive(false);
    }
}
