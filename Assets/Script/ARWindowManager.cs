using UnityEngine;
using TMPro;

public class ARWindowManager : MonoBehaviour
{
    // Singleton agar mudah dipanggil oleh marker mana saja
    public static ARWindowManager Instance;

    [Header("Komponen UI Text")]
    public TextMeshProUGUI txtJudul;
    public TextMeshProUGUI txtInformasi;

    [Header("Pesan Default (Saat Tidak Ada Scan)")]
    public string judulDefault = "Arahkan Kamera";
    public string infoDefault = "Silakan arahkan kamera ke salah satu gambar target untuk melihat detail objek.";

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // Set tampilan awal saat aplikasi dibuka
        ResetTampilanUI();
    }

    // Fungsi yang akan dipanggil otomatis saat marker TERDETEKSI
    public void TampilkanDataObjek(string judulBaru, string infoBaru)
    {
        txtJudul.text = judulBaru;
        txtInformasi.text = infoBaru;
    }

    // Fungsi yang akan dipanggil otomatis saat marker HILANG
    public void ResetTampilanUI()
    {
        txtJudul.text = judulDefault;
        txtInformasi.text = infoDefault;
    }
}