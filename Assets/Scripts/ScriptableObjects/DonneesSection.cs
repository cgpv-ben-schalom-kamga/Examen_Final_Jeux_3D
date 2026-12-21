using UnityEngine;

/// <summary>
/// Données de configuration d'une section du parcours
/// </summary>
[CreateAssetMenu(fileName = "DonneesSection", menuName = "Donnees/Section")]
public class DonneesSection : ScriptableObject
{
    /// <summary>
    /// Nom de la section affiché à l'écran
    /// </summary>
    [SerializeField, Tooltip("Nom de la section")]
    private string nomSection;
    public string NomSection => nomSection;

    /// <summary>
    /// Objectif de la section affiché à l'écran
    /// </summary>
    [SerializeField, Tooltip("Objectif de la section")]
    private string objectifSection;
    public string ObjectifSection => objectifSection;

    /// <summary>
    /// Nombre de pièces à ramasser dans la section
    /// </summary>
    [SerializeField, Tooltip("Nombre de fragments à collecter dans la section")]
    private int nombreFragment;
    public int NombreFragment => nombreFragment;

    /// <summary>
    /// Temps alloué pour finir la section, en secondes
    /// </summary>
    [SerializeField, Tooltip("Temps alloué pour finir la section")]
    private float tempsAlloue;
    public float TempsAlloue => tempsAlloue;

}
