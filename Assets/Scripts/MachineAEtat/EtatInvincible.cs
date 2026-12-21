using System.Collections;
using UnityEngine;

public class EtatInvincible: EtatJoueur
{
    private bool terminer =false;

    /// <summary>
    /// Retourne à l'etat normal a la fin des 3 secondes d'invincibilité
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
    /// Lance le compte a rebours de 5s pour l'invincibilité
    /// </summary>
    /// <param name="joueur">le joueur</param>
    public override void OnEntrer(DeplacementJoueur joueur)
    {
        joueur.StartCoroutine(AttendreFin());
    }

    

    /// <summary>
    /// le joueur devient invincible pendant  3 secondes
    /// </summary>
    /// <returns></returns>
    private IEnumerator AttendreFin()
    {
        yield return new WaitForSeconds(3.0f);
        terminer = true;
    }
}
