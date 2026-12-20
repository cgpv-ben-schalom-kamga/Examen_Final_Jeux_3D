using System;
using TMPro;
using UnityEngine;

public class CompteurPieces : MonoBehaviour
{
    /// <summary>
    /// Texte pour afficher le chrono de chaque section
    /// </summary>
    [SerializeField, Tooltip("Champ texte pour le  ombre de piece")]
    private TextMeshProUGUI texteCompteur;

    private string nomSection;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GestionParcours.Instance.FragmentRamasse += MettreAJourCompteur;
        GestionParcours.Instance.SectionCommencee += ChangeSection;
        ChangeSection(GestionParcours.Instance.SectionActuelle);
    }

    /// <summary>
    /// Change le nom de la section
    /// </summary>
    /// <param name="section">Section en cours</param>
    private void ChangeSection(DonneesSection section)
    {
        Debug.Log(section.name);
        nomSection = section.name;
        texteCompteur.text = nomSection + " - Pièces : 0";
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
    /// Mettre a jour le compteur de nomre de pieces ramasser
    /// </summary>
    /// <param name="fragmentsRamasses">Le nombre de pieces ramasser par le joueur</param>
    private void MettreAJourCompteur(int fragmentsRamasses)
    {
        texteCompteur.text = nomSection + " - Pièces : " + fragmentsRamasses;
    }
    
}
