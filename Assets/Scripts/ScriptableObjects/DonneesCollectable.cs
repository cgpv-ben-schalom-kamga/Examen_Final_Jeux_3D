using UnityEngine;

/// <summary>
/// Données de configuration des collectables
/// </summary>
[CreateAssetMenu(fileName = "DonneesCollectable", menuName = "Donnees/Collectable")]
public class DonneesCollectable : ScriptableObject
{
    /// <summary>
    /// Nom du collectable
    /// </summary>
    [SerializeField, Tooltip("Nom du collectable")]
    private string nom;
    public string Nom => nom;

    /// <summary>
    /// Nombre de points gagnés par le joueur quand il ramasse le collectable
    /// </summary>
    [SerializeField, Tooltip("Nombre de points gagnés par le joueur à la collecte")]
    private int valeur;
    public int Valeur => valeur;

    /// <summary>
    /// Temps, en secondes, avant que le collectable change de position
    /// </summary>
    [SerializeField, Tooltip("Temps avant de déplacer le collectable dans la scène")]
    private float intervalleDeplacement;
    public float IntervalleDeplacement => intervalleDeplacement;

}
