using UnityEngine;

public class GlobalAudioPopupSystem : MonoBehaviour
{
    public static GlobalAudioPopupSystem Instance;
    private AudioSource audioSource;

    void Awake()
    {
        // Sistem abadi untuk mempertahankan AudioSource tunggal
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            audioSource = GetComponent<AudioSource>();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public AudioSource GetAudioSource()
    {
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
        return audioSource;
    }
}