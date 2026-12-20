using UnityEditor.Rendering;
using UnityEngine;

/// <summary>
/// État étourdit du joueur quand il entre en collision
/// avec un obstacle
/// Insipiré de Ouellet, A. (2026). Machine à états. 420-5A4-VI Jeux 3D. https://cours-alexandre-ouellet.github.io/jeux-3d/programmer/machine-etats/
/// </summary>
public class EtatEtourdi : EtatJoueur
{
    private float tempsEcoule = 0; //temps de l'etourdissement

    private float dureeEtourdi = 2f;


    /// <summary>
    /// Effectue des traitements lors de l'etat étourdit du joueur 
    /// </summary>
    /// <param name="joueur">le joueur</param>
    /// <return>L'état du joueur  à la prochaine frame.</return>
    public override EtatJoueur OnExecuter(DeplacementJoueur joueur)
    {
        tempsEcoule += Time.deltaTime;

        //Ligne generer par claude IA, afin de faire clignoter mon joueur durant la période de choc
        //lorsqu'il a toucher un obstacle
        joueur.Apparence.enabled = (int)((tempsEcoule * 8)) % 2 == 0;

        if (tempsEcoule >= dureeEtourdi)
        {
            return new EtatNormal();
        }

        return this;
    }

    /// <summary>
    /// Remet la propriete estTouche du joueur à faux
    /// lorsque le joueur devient etourdit et enleeve la possibilité de bouer au joueur
    /// </summary>
    /// <param name="joueur">le joueur</param>
    public override void OnEntrer(DeplacementJoueur joueur)
    {
        joueur.EstTouche = false;
        joueur.PeutBouger = false;
        //Ligne generer par claude IA pour repousser mon joueur lorsque il entre en collision avec un obstacle
        //afin d'eviter un boucle de l'état étourdi
        joueur.GetComponent<Rigidbody>().AddForce(-joueur.transform.forward * 5f, ForceMode.Impulse);
    }

    /// <summary>
    /// Permet au joueur de bouger à nouveau
    /// </summary>
    /// <param name="joueur"></param>
    public override void OnSortir(DeplacementJoueur joueur)
    {
        joueur.PeutBouger = true;
        joueur.Apparence.enabled = true;
    }

}
