using UnityEngine;

/// <summary>
/// Données de configuration des collectables
/// </summary>
[CreateAssetMenu(fileName = "DonneesCollectable", menuName = "Donnees/Collectable")]
public class DonneesCollectable : ScriptableObject
{
    [SerializeField, Tooltip("Nom du collectable")]
    private string nom;
    public string Nom => nom;

    [SerializeField, Tooltip("Nombre de point gagner par le joueur à la collecte")]
    private int valeur;
    public int Valeur => valeur;

    [SerializeField, Tooltip("Temps avant de deplacer le collectable dans la scene")]
    private float intervalleDeplacement;
    public float IntervalleDeplacement => intervalleDeplacement;

}
