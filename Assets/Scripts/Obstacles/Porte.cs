using UnityEngine;

public class Porte : MonoBehaviour
{
    [SerializeField, Tooltip("Clé pour ouvrir la porte dans la section 1")]
    private Cle laCle;

    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    /// <summary>
    /// 
    /// </summary>
    private void Start()
    {
        laCle.CleRamassee += OuvrirPorte;
    }

    /// <summary>
    /// 
    /// </summary>
    private void OnDestroy()
    {
        if(laCle != null)
            laCle.CleRamassee -= OuvrirPorte;
    }

    /// <summary>
    /// Ouvrir la porte de la section 1
    /// </summary>
    private void OuvrirPorte()
    {
        animator.SetTrigger("Ouvrir");
    }
}
