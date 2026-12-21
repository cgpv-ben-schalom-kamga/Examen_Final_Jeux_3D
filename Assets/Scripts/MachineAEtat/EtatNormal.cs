using UnityEngine;

/// <summary>
/// État normal du joueur
/// </summary>
public class EtatNormal: EtatJoueur
{
    /// <summary>
    /// Passe à l'état étourdi si le joueur touche un obstacle,
    /// ou à l'état invincible s'il ramasse le booster
    /// </summary>
    /// <param name="joueur">le joueur</param>
    /// <return>L'état du joueur  à la prochaine frame.</return>
    public override EtatJoueur OnExecuter(DeplacementJoueur joueur)
    {
        if (joueur.EstTouche)
            return new EtatEtourdi();

        if(joueur.InvincibiliteRamassee)
        {
            joueur.InvincibiliteRamassee = false;
            return new EtatInvincible();
        }

        return this;
    }
}
