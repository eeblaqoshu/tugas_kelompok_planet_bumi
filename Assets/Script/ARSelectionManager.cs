using UnityEngine;

public class ARSelectionManager : MonoBehaviour
{
    public static ARSelectionManager Instance;

    // Menyimpan ID objek yang sedang dipilih pengguna
    public string targetTerpilih = "";

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Menjaga data tidak hilang saat pindah scene
        }
        else
        {
            Destroy(gameObject);
        }
    }
}