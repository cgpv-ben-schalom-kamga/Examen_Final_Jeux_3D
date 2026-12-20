using UnityEngine;

public class boostInvincible : MonoBehaviour
{
    /// <summary>
    /// Détecte la colision entre le joueur et le collectable
    /// </summary>
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            DeplacementJoueur joueur = other.GetComponent<DeplacementJoueur>();
            joueur.InvincibiliteRamasser = true;
            gameObject.SetActive(false);
        }
    }
}
