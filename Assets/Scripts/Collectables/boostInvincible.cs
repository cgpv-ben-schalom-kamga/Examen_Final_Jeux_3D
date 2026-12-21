using UnityEngine;

/// <summary>
/// Booster qui rend le joueur invincible quand il le ramasse
/// </summary>
public class BoostInvincible : MonoBehaviour
{
    /// <summary>
    /// Détecte la collision entre le joueur et le booster d'invincibilité
    /// </summary>
    /// <param name="other"> Le collider qui entre dans le booster</param>
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            DeplacementJoueur joueur = other.GetComponent<DeplacementJoueur>();
            joueur.InvincibiliteRamassee = true;
            gameObject.SetActive(false);
        }
    }
}
