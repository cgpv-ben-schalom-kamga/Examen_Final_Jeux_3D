using System;
using TMPro;
using UnityEngine;

public class CompteurPieces : MonoBehaviour
{
    /// <summary>
    /// Texte pour afficher le chrono de chaque section
    /// </summary>
    [SerializeField, Tooltip("Champ texte pour le nombre de piece")]
    private TextMeshProUGUI texteCompteur;

    /// <summary>
    /// Texte pour afficher l'objectif de chaque section
    /// </summary>
    [SerializeField, Tooltip("Champ texte pour l'objectif de la section")]
    private TextMeshProUGUI texteObjectif;

    private string nomSection;
    private int nombreDeFragmentDeLaSection;


  
    void Start()
    {
        GestionParcours.Instance.FragmentRamasse += MettreAJourCompteur;
        GestionParcours.Instance.SectionCommencee += ChangeSection;
        ChangeSection(GestionParcours.Instance.SectionActuelle);
    }

    /// <summary>
    /// Change le nom de la section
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
    /// on se désabonne de l'événement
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
    /// Mettre a jour le compteur de nombre de pieces ramasser
    /// </summary>
    /// <param name="fragmentsRamasses">Le nombre de pieces ramasser par le joueur</param>
    private void MettreAJourCompteur(int fragmentsRamasses)
    {
        texteCompteur.text = nomSection + " - Pièces : " + fragmentsRamasses + " / " + nombreDeFragmentDeLaSection ;
    }
    
}
