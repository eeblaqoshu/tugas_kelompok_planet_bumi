using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class VoiceOverManager : MonoBehaviour
{
    [Header("Komponen UI Utama")]
    public GameObject panelInformasiLengkap; 
    public Button btnBacakanInformasi;
    public TextMeshProUGUI txtBacakanInformasi; 

    [Header("Tombol Kontrol SFX")]
    public Button btnMuteSFX; // Tarik tombol logo nada di pojok kanan bawah ke sini

    [Header("Panel Popup Lokal SFX (Seret dari Canvas)")]
    public GameObject panelPopupMatikanSFX;  
    public GameObject panelPopupHidupkanSFX; 

    private AudioSource audioSourceVoiceOver; 
    private AudioSource audioSourceSFX;       
    private AudioSource globalBacksoundSource; 

    private AudioClip audioDeskripsi;
    private AudioClip audioSFXObjek;

    // Variabel status untuk menyimpan apakah SFX boleh berputar atau tidak
    private bool sfxAktif = true; 

    void Start()
    {
        // 1. Hubungkan tombol utama
        if (btnBacakanInformasi != null)
        {
            btnBacakanInformasi.onClick.RemoveAllListeners();
            btnBacakanInformasi.onClick.AddListener(KelolaVoiceOver);
        }

        // 2. Hubungkan tombol kontrol musik/SFX di pojok kanan bawah
        if (btnMuteSFX != null)
        {
            btnMuteSFX.onClick.RemoveAllListeners();
            btnMuteSFX.onClick.AddListener(KlikTombolMuteSFX);
        }

        // 3. Setup Audio Source
        audioSourceVoiceOver = gameObject.AddComponent<AudioSource>();
        audioSourceVoiceOver.playOnAwake = false; 

        audioSourceSFX = gameObject.AddComponent<AudioSource>();
        audioSourceSFX.playOnAwake = false;
        audioSourceSFX.loop = true; 

        GameObject globalAudioObj = GameObject.Find("Global_Backsound_System");
        if (globalAudioObj != null)
        {
            globalBacksoundSource = globalAudioObj.GetComponent<AudioSource>();
        }

        // Sembunyikan semua UI & Popup di awal scene
        SembunyikanUIInformasi();
        SembunyikanSemuaPopupSFX();
    }

    void Update()
    {
        // Jika narasi selesai berputar sendiri, kembalikan teks tombol dan volume backsound utama
        if (audioSourceVoiceOver != null && !audioSourceVoiceOver.isPlaying && txtBacakanInformasi != null && txtBacakanInformasi.text == "HENTIKAN BACA")
        {
            txtBacakanInformasi.text = "BACAKAN INFORMASI";
            PulihkanMusikUtama();
        }
    }

    public void KelolaVoiceOver()
    {
        if (audioSourceVoiceOver == null || audioDeskripsi == null) return;

        if (audioSourceVoiceOver.isPlaying)
        {
            audioSourceVoiceOver.Stop();
            if (txtBacakanInformasi != null) txtBacakanInformasi.text = "BACAKAN INFORMASI";
            PulihkanMusikUtama();
        }
        else
        {
            RedupkanMusikUtama();
            audioSourceVoiceOver.clip = audioDeskripsi;
            audioSourceVoiceOver.Play();
            if (txtBacakanInformasi != null) txtBacakanInformasi.text = "HENTIKAN BACA";
        }
    }

    // --- LOGIKA KONTROL VOLUME (MIXING) ---

    private void RedupkanMusikUtama() 
    { 
        if (globalBacksoundSource != null) 
        {
            // Mengecilkan musik latar global menjadi 15% agar SFX Objek & Voice Over mendominasi
            globalBacksoundSource.volume = 0.15f; 
        } 
    }

    private void PulihkanMusikUtama() 
    { 
        if (globalBacksoundSource != null) 
        {
            // Kembalikan ke volume penuh (100%)
            globalBacksoundSource.volume = 1.0f; 
        } 
    }

    // --- LOGIKA POPUP MANAGER UNTUK SFX ---

    public void KlikTombolMuteSFX()
    {
        SembunyikanSemuaPopupSFX();

        // Cek status SFX saat ini untuk menentukan popup mana yang muncul
        if (sfxAktif)
        {
            if (panelPopupMatikanSFX != null) panelPopupMatikanSFX.SetActive(true);
        }
        else
        {
            if (panelPopupHidupkanSFX != null) panelPopupHidupkanSFX.SetActive(true);
        }
    }

    public void OpsiIyaMatikanSFX()
    {
        sfxAktif = false;
        if (audioSourceSFX != null && audioSourceSFX.isPlaying)
        {
            audioSourceSFX.Stop(); // Matikan SFX yang sedang berputar sekarang
        }
        SembunyikanSemuaPopupSFX();
    }

    public void OpsiIyaHidupkanSFX()
    {
        sfxAktif = true;
        
        // Jika SFX dihidupkan kembali saat objek 3D sedang aktif di layar, langsung putar suaranya
        if (audioSourceSFX != null && !audioSourceSFX.isPlaying && audioSFXObjek != null)
        {
            audioSourceSFX.clip = audioSFXObjek;
            audioSourceSFX.volume = 1.0f; // Tetap kunci di volume maksimal
            audioSourceSFX.Play();
        }
        SembunyikanSemuaPopupSFX();
    }

    public void SembunyikanSemuaPopupSFX()
    {
        if (panelPopupMatikanSFX != null) panelPopupMatikanSFX.SetActive(false);
        if (panelPopupHidupkanSFX != null) panelPopupHidupkanSFX.SetActive(false);
    }

    // --- FUNGSI SENSOR DETEKSI VUFORIA ---

    public void MunculkanUIInformasi(string namaObjek)
    {
        string targetSeharusnya = "";
        if (ARSelectionManager.Instance != null)
        {
            targetSeharusnya = ARSelectionManager.Instance.targetTerpilih.ToLower().Trim();
        }

        if (namaObjek.ToLower().Trim() == targetSeharusnya)
        {
            if (panelInformasiLengkap != null) panelInformasiLengkap.SetActive(true);
            if (txtBacakanInformasi != null) txtBacakanInformasi.text = "BACAKAN INFORMASI";

            // 1. Redupkan musik global sejak awal marker terdeteksi agar efek suara objek terasa megah
            RedupkanMusikUtama();

            // Muat file narasi
            string namaFileAudio = "voice/" + namaObjek.ToLower().Trim() + "_voice";
            audioDeskripsi = Resources.Load<AudioClip>(namaFileAudio);

            // Muat file SFX
            string namaFileSFX = "sfx/" + namaObjek.ToLower().Trim() + "_sfx";
            audioSFXObjek = Resources.Load<AudioClip>(namaFileSFX);

            // Hanya mainkan SFX secara otomatis JIKA status sfxAktif bernilai TRUE
            if (sfxAktif && audioSFXObjek != null && audioSourceSFX != null)
            {
                audioSourceSFX.clip = audioSFXObjek;
                audioSourceSFX.volume = 1.0f; // Kunci volume SFX objek di tingkat maksimal (100%)
                audioSourceSFX.Play();
            }
        }
    }

    public void SembunyikanUIInformasi()
    {
        if (panelInformasiLengkap != null) panelInformasiLengkap.SetActive(false);

        if (audioSourceVoiceOver != null && audioSourceVoiceOver.isPlaying) audioSourceVoiceOver.Stop();
        if (audioSourceSFX != null && audioSourceSFX.isPlaying) audioSourceSFX.Stop();

        PulihkanMusikUtama();
        audioDeskripsi = null; 
        audioSFXObjek = null;
        
        // Tutup juga popup SFX jika objek hilang agar tidak mengganggu layar scanner
        SembunyikanSemuaPopupSFX();
    }
}