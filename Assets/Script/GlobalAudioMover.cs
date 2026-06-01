using UnityEngine;
using UnityEngine.SceneManagement;

public class GlobalAudioMover : MonoBehaviour
{
    public static GlobalAudioMover Instance;
    private AudioSource audioSource;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // HANYA objek audio ini saja yang abadi secara aman!
            audioSource = GetComponent<AudioSource>();
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Ganti "DetailObjek" sesuai nama scene AR Anda
        if (scene.name == "DetailObjek")
        {
            if (audioSource != null && audioSource.isPlaying)
            {
                audioSource.Pause();
            }
        }
        else
        {
            // Jika kembali ke menu utama/pilih objek, hidupkan lagi jika tidak distop manual
            if (audioSource != null && !audioSource.isPlaying)
            {
                audioSource.Play();
            }
        }
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}