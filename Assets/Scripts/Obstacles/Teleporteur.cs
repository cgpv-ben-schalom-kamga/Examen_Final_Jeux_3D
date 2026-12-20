using UnityEngine;

public class Teleporteur : MonoBehaviour
{
    [SerializeField, Tooltip("Zone de départ de la section 2")]
    private Transform departSection2;

    /// <summary>
    /// Deplacer le joueur dans la section 2
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Rigidbody rigidbodyJoueur = other.GetComponent<Rigidbody>();
            rigidbodyJoueur.position = departSection2.position;
            rigidbodyJoueur.linearVelocity = Vector3.zero;
        }
    }
}
