using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LigneArriver : MonoBehaviour
{
    [SerializeField, Tooltip("Les pieces requises pour completer le niveau")]
    private GameObject[] piecesRequises;

    [SerializeField, Tooltip("L'écran de fin")]
    private GameObject ecranFin;

    [SerializeField, Tooltip("Chronometre des sections")]
    private Chrono chronoSection;

    /// <summary>
    /// Termine le parcours de la zone 3 si 
    /// toutes les pieces sont ramassées
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            for (int i = 0; i < piecesRequises.Length; ++i)
            {
                //Suggestion de l'utilisation de activeSelf par claude IA pour verifier si il existe 
                //une piece de la section qui n'est pas ramasser
                if (piecesRequises[i].activeSelf)
                    return;
            }

            ecranFin.SetActive(true);
            other.GetComponent<DeplacementJoueur>().PeutBouger = false;
            chronoSection.enabled = false;
        }
    }

    /// <summary>
    /// Methode pour recommencer le jeu
    /// </summary>
    public void Recommencer()
    {
        //inspire de : https://docs.unity.com/en-us/engine/6000.0/script-reference/unityengine/scenemanagement/scenemanager/loadscene
        // https://docs.unity3d.com/6000.1/Documentation/ScriptReference/SceneManagement.Scene-name.html
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        Debug.Log("test");
    }
}
