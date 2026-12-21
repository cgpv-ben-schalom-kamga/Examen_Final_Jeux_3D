using UnityEngine;

/// <summary>
/// Porte de la section 1 qui s'ouvre quand le joueur ramasse la clé
/// </summary>
public class Porte : MonoBehaviour
{
    /// <summary>
    /// Clé qui ouvre la porte
    /// </summary>
    [SerializeField, Tooltip("Clé pour ouvrir la porte dans la section 1")]
    private Cle laCle;

    /// <summary>
    /// Animator qui joue l'animation d'ouverture de la porte
    /// </summary>
    private Animator animator;

    /// <summary>
    /// Récupère l'Animator de la porte
    /// </summary>
    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    /// <summary>
    /// S'abonne à l'événement CleRamassee
    /// </summary>
    private void Start()
    {
        laCle.CleRamassee += OuvrirPorte;
    }

    /// <summary>
    /// Se désabonne de l'événement CleRamassee
    /// </summary>
    private void OnDestroy()
    {
        if(laCle != null)
            laCle.CleRamassee -= OuvrirPorte;
    }

    /// <summary>
    /// Ouvre la porte de la section 1
    /// </summary>
    private void OuvrirPorte()
    {
        animator.SetTrigger("Ouvrir");
    }
}
