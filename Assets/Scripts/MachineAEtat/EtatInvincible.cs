using System.Collections;
using UnityEngine;

/// <summary>
/// État invincible du joueur après avoir ramassé le booster : les obstacles ne l'étourdissent pas
/// </summary>
public class EtatInvincible: EtatJoueur
{
    /// <summary>
    /// Indique si la durée d'invincibilité est terminée
    /// </summary>
    private bool terminer =false;

    /// <summary>
    /// Retourne à l'état normal à la fin des 3 secondes d'invincibilité
    /// </summary>
    /// <param name="joueur">le joueur</param>
    /// <return>L'état du joueur  à la prochaine frame.</return>
    public override EtatJoueur OnExecuter(DeplacementJoueur joueur)
    {
        joueur.EstTouche = false;

        if (terminer)
            return new EtatNormal();

        return this;
    }

    /// <summary>
    /// Lance le compte à rebours de 3 secondes pour l'invincibilité
    /// </summary>
    /// <param name="joueur">le joueur</param>
    public override void OnEntrer(DeplacementJoueur joueur)
    {
        joueur.StartCoroutine(AttendreFin());
    }

    

    /// <summary>
    /// Le joueur devient invincible pendant 3 secondes
    /// </summary>
    /// <returns>L'énumérateur utilisé par la coroutine</returns>
    private IEnumerator AttendreFin()
    {
        yield return new WaitForSeconds(3.0f);
        terminer = true;
    }
}
