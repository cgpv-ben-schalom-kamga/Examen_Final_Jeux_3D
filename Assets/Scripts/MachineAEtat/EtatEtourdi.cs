using UnityEngine;

/// <summary>
/// État étourdi du joueur quand il entre en collision
/// avec un obstacle
/// </summary>
public class EtatEtourdi : EtatJoueur
{
    /// <summary>
    /// Temps passé dans l'état étourdi
    /// </summary>
    private float tempsEcoule = 0; 

    /// <summary>
    /// Durée de l'étourdissement, en secondes
    /// </summary>
    private float dureeEtourdi = 2f;


    /// <summary>
    /// Fait clignoter le joueur et le remet à l'état normal après la durée de l'étourdissement
    /// </summary>
    /// <param name="joueur">le joueur</param>
    /// <return>L'état du joueur  à la prochaine frame.</return>
    public override EtatJoueur OnExecuter(DeplacementJoueur joueur)
    {
        tempsEcoule += Time.deltaTime;

        //Ligne générée par Claude IA afin de faire clignoter mon joueur durant la période de choc
        //lorsqu'il a touché un obstacle
        joueur.Apparence.enabled = (int)((tempsEcoule * 8)) % 2 == 0;

        if (tempsEcoule >= dureeEtourdi)
        {
            return new EtatNormal();
        }

        return this;
    }

    /// <summary>
    /// Remet la propriété EstTouche du joueur à faux lorsqu'il devient étourdi,
    /// l'empêche de bouger et le repousse vers l'arrière
    /// </summary>
    /// <param name="joueur">le joueur</param>
    public override void OnEntrer(DeplacementJoueur joueur)
    {
        joueur.EstTouche = false;
        joueur.PeutBouger = false;
        //Ligne générée par Claude IA pour repousser mon joueur lorsqu'il entre en collision avec un obstacle
        //afin d'éviter une boucle de l'état étourdi
        joueur.GetComponent<Rigidbody>().AddForce(-joueur.transform.forward * 5f, ForceMode.Impulse);
    }

    /// <summary>
    /// Permet au joueur de bouger à nouveau
    /// </summary>
    /// <param name="joueur">Le joueur qui sort de l'état étourdi</param>
    public override void OnSortir(DeplacementJoueur joueur)
    {
        joueur.PeutBouger = true;
        joueur.Apparence.enabled = true;
    }

}
