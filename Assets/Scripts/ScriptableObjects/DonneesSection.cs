using UnityEngine;

/// <summary>
/// Données de configuration d'une section du parcours
/// </summary>
[CreateAssetMenu(fileName = "DonneesSection", menuName = "Donnees/Section")]
public class DonneesSection : ScriptableObject
{
    [SerializeField, Tooltip("Nom de la section")]
    private string nomSection;
    public string NomSection => nomSection;

    [SerializeField, Tooltip("Objectif de la section")]
    private string objectifSection;
    public string ObjectifSection => objectifSection;

    [SerializeField, Tooltip("Nombre de fragment à collecter dans la section")]
    private int nombreFragment;
    public int NombreFragment => nombreFragment;

    [SerializeField, Tooltip("Temps alloué pour finir la section")]
    private float tempsAlloue;
    public float TempsAlloue => tempsAlloue;

}
