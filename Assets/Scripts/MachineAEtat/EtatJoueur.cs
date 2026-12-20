using UnityEngine;

/// <summary>
/// Classe de base pour définir un état du joueur.
/// </summary>
public abstract class EtatJoueur
{

    /// <summary>
    /// Effectue des traitements dans la première frame où le joueur est dans cet état.
    /// Insipiré de Ouellet, A. (2026). Machine à états. 420-5A4-VI Jeux 3D. https://cours-alexandre-ouellet.github.io/jeux-3d/programmer/machine-etats/
    /// </summary>
    /// <param name="joueur">Le joueur qui entre dans l'état.</param>
    public virtual void OnEntrer(DeplacementJoueur joueur)
    {
        
    }

    /// <summary>
    /// Effectue des traitements pour chacune des frames où le joueur est dans cet état.
    /// Insipiré de Ouellet, A. (2026). Machine à états. 420-5A4-VI Jeux 3D. https://cours-alexandre-ouellet.github.io/jeux-3d/programmer/machine-etats/
    /// </summary>
    /// <param name="joueur">Le joueur qui est dans l'état.</param>
    /// <return>L'état du joueur à la prochaine frame.</return>
    public virtual EtatJoueur OnExecuter(DeplacementJoueur joueur)
    {
        return this;
    }

    /// <summary>
    /// Effectue des traitements dans la dernière frame où le joueur est dans cet état.
    ///  Insipiré de Ouellet, A. (2026). Machine à états. 420-5A4-VI Jeux 3D. https://cours-alexandre-ouellet.github.io/jeux-3d/programmer/machine-etats/
    /// </summary>
    /// <param name="joueur">Le joueur qui sort de l'état.</param>
    public virtual void OnSortir(DeplacementJoueur joueur)
    {

    }
    
}
