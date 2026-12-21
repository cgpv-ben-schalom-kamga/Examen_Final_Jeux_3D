using System;
using TMPro;
using UnityEngine;

/// <summary>
/// Affiche le nom de la section, l'objectif et le nombre de pièces ramassées
/// </summary>
public class CompteurPieces : MonoBehaviour
{
    /// <summary>
    /// Texte pour afficher le nom de la section et le nombre de pièces ramassées
    /// </summary>
    [SerializeField, Tooltip("Champ texte pour le nombre de pièces")]
    private TextMeshProUGUI texteCompteur;

    /// <summary>
    /// Texte pour afficher l'objectif de chaque section
    /// </summary>
    [SerializeField, Tooltip("Champ texte pour l'objectif de la section")]
    private TextMeshProUGUI texteObjectif;

    /// <summary>
    /// Nom de la section en cours
    /// </summary>
    private string nomSection;

    /// <summary>
    /// Nombre de pièces à ramasser dans la section en cours
    /// </summary>
    private int nombreDeFragmentDeLaSection;


    /// <summary>
    /// S'abonne aux événements FragmentRamasse et SectionCommencee et affiche la première section
    /// </summary>
    void Start()
    {
        GestionParcours.Instance.FragmentRamasse += MettreAJourCompteur;
        GestionParcours.Instance.SectionCommencee += ChangeSection;
        ChangeSection(GestionParcours.Instance.SectionActuelle);
    }

    /// <summary>
    /// Met à jour le nom de la section, le compteur de pièces et l'objectif
    /// Source pour les balises dans le texte: Unity Technologies. (s. d.). Rich text. TextMesh Pro 4.0. https://docs.unity3d.com/Packages/com.unity.textmeshpro@4.0/manual/RichText.html
    /// </summary>
    /// <param name="section">Section en cours</param>
    private void ChangeSection(DonneesSection section)
    {
        nomSection = section.NomSection;
        nombreDeFragmentDeLaSection = section.NombreFragment;
        texteCompteur.text = nomSection + " - Pièces : 0";
        texteObjectif.text = "<B><U>Objectif de la section :</U></B> " + section.ObjectifSection;
    }

    /// <summary>
    /// Se désabonne des événements FragmentRamasse et SectionCommencee
    /// </summary>
    private void OnDestroy()
    {
        if (GestionParcours.Instance != null)
        {
            GestionParcours.Instance.FragmentRamasse -= MettreAJourCompteur;
            GestionParcours.Instance.SectionCommencee -= ChangeSection;
        }   
    }

    /// <summary>
    /// Met à jour le compteur de pièces ramassées
    /// </summary>
    /// <param name="fragmentsRamasses">Le nombre de pieces ramasser par le joueur</param>
    private void MettreAJourCompteur(int fragmentsRamasses)
    {
        texteCompteur.text = nomSection + " - Pièces : " + fragmentsRamasses + " / " + nombreDeFragmentDeLaSection ;
    }
    
}
