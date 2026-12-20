using UnityEngine;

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
            TempsEcoule += Time.deltaTime;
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
    }

 
}
