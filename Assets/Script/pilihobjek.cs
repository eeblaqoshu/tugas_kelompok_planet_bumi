using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class pilihobjek : MonoBehaviour
{
    [Header("Referensi Tombol di Scene Ini")]
    public Button btnBacksoundPilihObjek; 

    [Header("Panel Popup Lokal (Tarik dari Canvas Scene Ini)")]
    public GameObject panelPopupMatikanLokal;  
    public GameObject panelPopupHidupkanLokal; 

    private AudioSource globalAudioSource;
    private bool sedangLoading = false; // Pengaman agar tombol tidak ditekan double saat loading

    void Start()
    {
        // Mencari objek Global_Backsound_System yang terbang dari halaman Home
        GameObject globalAudioObj = GameObject.Find("Global_Backsound_System");

        if (globalAudioObj != null)
        {
            // Mengambil komponen AudioSource global yang memutar musik sejak halaman Home
            globalAudioSource = globalAudioObj.GetComponent<AudioSource>();
        }

        // Hubungkan tombol utama di scene ini ke fungsi pengecekan popup lokal
        if (btnBacksoundPilihObjek != null)
        {
            btnBacksoundPilihObjek.onClick.RemoveAllListeners();
            btnBacksoundPilihObjek.onClick.AddListener(KlikTombolBacksoundLokal);
        }

        // Pastikan semua popup lokal dalam kondisi tertutup di awal scene
        SembunyikanSemuaPopup();
        sedangLoading = false;
    }

    // --- LOGIKA UTAMA TOMBOL BACKSOUND LOKAL ---

    public void KlikTombolBacksoundLokal()
    {
        if (sedangLoading) return; // Abaikan jika aplikasi sedang proses pindah scene

        SembunyikanSemuaPopup();

        // Jika audio global ditemukan dan musiknya sedang menyala, buka popup MATIKAN
        if (globalAudioSource != null && globalAudioSource.isPlaying)
        {
            if (panelPopupMatikanLokal != null) 
                panelPopupMatikanLokal.SetActive(true);
        }
        // Jika musiknya sedang mati/berhenti, buka popup HIDUPKAN
        else
        {
            if (panelPopupHidupkanLokal != null) 
                panelPopupHidupkanLokal.SetActive(true);
        }
    }

    // Fungsi jika pengguna menekan tombol "IYA" pada popup MATIKAN lokal
    public void OpsiIyaMatikanLokal()
    {
        if (globalAudioSource != null) 
            globalAudioSource.Stop(); // Mematikan musik global
            
        SembunyikanSemuaPopup();
    }

    // Fungsi jika pengguna menekan tombol "IYA" pada popup HIDUPKAN lokal
    public void OpsiIyaHidupkanLokal()
    {
        if (globalAudioSource != null) 
            globalAudioSource.Play(); // Menghidupkan kembali musik global
            
        SembunyikanSemuaPopup();
    }

    // Fungsi untuk tombol "TIDAK" atau menyembunyikan panel
    public void SembunyikanSemuaPopup()
    {
        if (panelPopupMatikanLokal != null) panelPopupMatikanLokal.SetActive(false);
        if (panelPopupHidupkanLokal != null) panelPopupHidupkanLokal.SetActive(false);
    }

    // --- FUNGSI NAVIGASI HALAMAN ANDA ---

    public void KembaliHome()
    {
        if (sedangLoading) return;
        SceneManager.LoadScene("SampleScene");
    }

    // Fungsi utama tombol pilih objek yang sudah dioptimasi untuk arsitektur IL2CPP Android
    public void PilihTargetDanPindahScene(string namaTarget)
    {
        // Pengaman agar user tidak menekan tombol objek lain berkali-kali saat proses loading dimulai
        if (sedangLoading) return; 

        if (ARSelectionManager.Instance != null)
        {
            ARSelectionManager.Instance.targetTerpilih = namaTarget;
        }

        // Menjalankan proses pemuatan scene DetailObjek di latar belakang (Async)
        StartCoroutine(MuatSceneDetailAsync()); 
    }

    // Coroutine untuk memuat Vuforia Engine secara aman tanpa membuat HP stuck/freeze
    IEnumerator MuatSceneDetailAsync()
    {
        sedangLoading = true;

        // Mulai memuat scene "DetailObjek" di background memory
        AsyncOperation operasiAsync = SceneManager.LoadSceneAsync("DetailObjek");

        // Selama scene belum selesai dimuat sempurna, biarkan sistem menunggu tanpa membekukan layar
        while (!operasiAsync.isDone)
        {
            yield return null;
        }
    }
}