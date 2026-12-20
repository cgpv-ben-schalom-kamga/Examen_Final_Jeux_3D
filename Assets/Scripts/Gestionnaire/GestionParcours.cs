using UnityEngine;

public class GestionParcours : MonoBehaviour
{
    public static GestionParcours Instance { get; private set; }

    [SerializeField, Tooltip("Données sur la section courante")]
    private DonneesSection donneesSection;

    private int fragmentsRamasses;
    private int pointage; //TODO: interface HUD

    public DonneesSection SectionActuelle { get => donneesSection; }

    /// <summary>
    /// Événement déclenché quand un fragment est ramassé
    /// </summary>
    public event System.Action<int> FragmentRamasse;

    /// <summary>
    /// Événement déclenché quand une nouvelle section commence
    /// </summary>
    public event System.Action<DonneesSection> SectionCommencee;

    private void Awake()
    {
        Instance = this;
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
}
