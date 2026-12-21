using UnityEngine;
using UnityEngine.Audio;

/// <summary>
/// Modifie le volume général du jeu à partir du slider
/// </summary>
public class GestionVolume: MonoBehaviour
{

    /// <summary>
    /// Mixer principal du jeu
    /// </summary>
    [SerializeField, Tooltip("Mixer principal du jeu")]
    private AudioMixer mixer;

    /// <summary>
    /// Volume minimal en décibels
    /// </summary>
    [SerializeField] private float minVolumeDecibel = -80f;

    /// <summary>
    /// Volume maximal en décibels
    /// </summary>
    [SerializeField] private float maxVolumeDecibel = 0f;


    /// <summary>
    /// Modifie le volume du mixer principal
    /// </summary>
    /// <param name="volume">Valeur du slider de volume, entre 0 et 1</param>
    public void ChangerVolume(float volume)
    {
        mixer.SetFloat("VolumeMaster", ConvertirLineaireVersExponentiel(volume));
    }

    /// <summary>
    /// Convertit une valeur linéaire du slider en volume en décibels
    /// Source : Ouellet, A. (2026). Sons. 420-5A4-VI Jeux 3D. https://cours-alexandre-ouellet.github.io/jeux-3d/programmer/sons/
    /// </summary>
    /// <param name="volumeLineaire">Valeur linéaire du volume, entre 0 et 1</param>
    /// <returns>Le volume correspondant, en décibels</returns>
    private float ConvertirLineaireVersExponentiel(float volumeLineaire)
    {
        float minDb = minVolumeDecibel / 10.0f - 12.0f;
        float maxDb = maxVolumeDecibel / 10.0f - 12.0f;
        float etenduDb = maxDb - minDb;
        float echelleExponentielle = Mathf.Lerp(1.0f, Mathf.Pow(3.321928f, etenduDb), volumeLineaire);
        float pourcentageLog = Mathf.Log(echelleExponentielle, 3.321928f) / etenduDb;
        float volumeDB = Mathf.Lerp(minVolumeDecibel, maxVolumeDecibel, pourcentageLog);
        return volumeDB;
    }
}
