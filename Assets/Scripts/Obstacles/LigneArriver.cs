using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Ligne d'arrivée de la section 3 qui termine la partie
/// </summary>
public class LigneArriver : MonoBehaviour
{
    /// <summary>
    /// Pièces à ramasser avant de pouvoir terminer le parcours
    /// </summary>
    [SerializeField, Tooltip("Les pièces requises pour compléter le niveau")]
    private GameObject[] piecesRequises;


    /// <summary>
    /// Termine le parcours de la zone 3 si
    /// toutes les pièces sont ramassées
    /// </summary>
    /// <param name="other">Le collider qui entre dans la ligne d'arrivée</param>
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            for (int i = 0; i < piecesRequises.Length; ++i)
            {
                //Suggestion de l'utilisation d'activeSelf par Claude IA pour vérifier s'il existe
                //une pièce de la section qui n'est pas ramassée
                if (piecesRequises[i].activeSelf)
                    return;
            }

            GestionParcours.Instance.TerminerPartie("Bravo, parcours terminé");
        }
    }

    /// <summary>
    /// Recommence le jeu en rechargeant la scène
    /// </summary>
    public void Recommencer()
    {
        //Inspiré de : https://docs.unity.com/en-us/engine/6000.0/script-reference/unityengine/scenemanagement/scenemanager/loadscene
        // https://docs.unity3d.com/6000.1/Documentation/ScriptReference/SceneManagement.Scene-name.html
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        Debug.Log("test");
    }
}
