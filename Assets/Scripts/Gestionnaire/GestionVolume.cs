using UnityEngine;
using UnityEngine.Audio;

public class GestionVolume: MonoBehaviour
{

    [SerializeField, Tooltip("Mixer principal du jeu")]
    private AudioMixer mixer;

    /// <summary>
    /// Source: Ouellet, A. (2026). Sons. 420-5A4-VI Jeux 3D. https://cours-alexandre-ouellet.github.io/jeux-3d/programmer/sons/
    /// </summary>
    [SerializeField] private float minVolumeDecibel = -80f;
    [SerializeField] private float maxVolumeDecibel = 0f;


    /// <summary>
    /// Modifier le volume
    /// </summary>
    /// <param name="volume"></param>
    public void ChangerVolume(float volume)
    {
        mixer.SetFloat("VolumeMaster", ConvertirLineaireVersExponentiel(volume));
    }

    /// <summary>
    /// Source: Ouellet, A. (2026). Sons. 420-5A4-VI Jeux 3D. https://cours-alexandre-ouellet.github.io/jeux-3d/programmer/sons/
    /// </summary>
    /// <param name="volumeLineaire"></param>
    /// <returns></returns>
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
