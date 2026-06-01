using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioPopupManager : MonoBehaviour
{
    // Cukup gunakan skrip ini sebagai pengontrol UI di dalam Canvas biasa (TANPA DontDestroyOnLoad)

    [Header("Komponen Audio (Tarik Global_Backsound_System Ke Sini)")]
    public AudioSource backsoundSource;

    [Header("Panel Popup UI")]
    public GameObject panelPopupMatikan;  
    public GameObject panelPopupHidupkan; 

    // Mencari otomatis komponen AudioSource global jika belum terpasang di Inspector
    void Start()
    {
        if (backsoundSource == null)
        {
            GameObject globalAudioObj = GameObject.Find("Global_Backsound_System");
            if (globalAudioObj != null)
            {
                backsoundSource = globalAudioObj.GetComponent<AudioSource>();
            }
        }
    }

    public void KlikTombolBacksound()
    {
        if (backsoundSource == null) return;

        panelPopupMatikan.SetActive(false);
        panelPopupHidupkan.SetActive(false);

        if (backsoundSource.isPlaying)
        {
            panelPopupMatikan.SetActive(true);
        }
        else
        {
            panelPopupHidupkan.SetActive(true);
        }
    }

    public void OpsiIyaMatikanMusik()
    {
        if (backsoundSource != null) backsoundSource.Stop();
        panelPopupMatikan.SetActive(false);
    }

    public void OpsiIyaHidupkanMusik()
    {
        if (backsoundSource != null) backsoundSource.Play();
        panelPopupHidupkan.SetActive(false);
    }

    public void OpsiTidak()
    {
        panelPopupMatikan.SetActive(false);
        panelPopupHidupkan.SetActive(false);
    }
}