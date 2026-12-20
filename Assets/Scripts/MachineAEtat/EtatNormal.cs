using UnityEngine;

/// <summary>
/// État normal du joueur
/// Insipiré de Ouellet, A. (2026). Machine à états. 420-5A4-VI Jeux 3D. https://cours-alexandre-ouellet.github.io/jeux-3d/programmer/machine-etats/
/// </summary>
public class EtatNormal: EtatJoueur
{
    /// <summary>
    /// Effectue des traitements lors de l'etat normal du joueur 
    /// </summary>
    /// <param name="joueur">le joueur</param>
    /// <return>L'état du joueur  à la prochaine frame.</return>
    public override EtatJoueur OnExecuter(DeplacementJoueur joueur)
    {
        if (joueur.EstTouche)
            return new EtatEtourdi();

        if(joueur.InvincibiliteRamasser)
        {
            joueur.InvincibiliteRamasser = false;
            return new EtatInvincible();
        }

        return this;
    }
}
