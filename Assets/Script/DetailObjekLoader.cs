using System.Collections;
using UnityEngine;

public class DetailObjekLoader : MonoBehaviour
{
    [Header("Masukkan 6 Objek 3D di sini")]
    public GameObject[] objek3D;

    [Header("Image Marker / AR Camera")]
    public GameObject imageMarker;

    [Header("Audio")]
    public AudioSource sfxSource;
    public AudioSource voiceOverSource;

    [Header("Loading Panel (Opsional tapi Disarankan)")]
    public GameObject loadingPanel;

    void Awake()
    {
        // Sembunyikan semua SEBELUM frame pertama
        // Ini kunci utama mencegah freeze di awal scene
        foreach (var obj in objek3D)
            if (obj != null) obj.SetActive(false);

        if (imageMarker != null) 
            imageMarker.SetActive(false);

        if (loadingPanel != null) 
            loadingPanel.SetActive(true);
    }

    void Start()
    {
        StartCoroutine(MuatSemuaAset());
    }

    IEnumerator MuatSemuaAset()
    {
        // Tunggu 2 frame agar Unity selesai setup internal
        yield return null;
        yield return null;

        // 1. Aktifkan Vuforia/Image Marker duluan
        if (imageMarker != null)
        {
            imageMarker.SetActive(true);
            yield return new WaitForSeconds(0.5f); // beri waktu Vuforia init
        }

        // 2. Aktifkan 6 objek 3D satu per satu (1 objek per frame)
        foreach (var obj in objek3D)
        {
            if (obj != null) obj.SetActive(true);
            yield return null; // spread load, tidak spike sekaligus
        }

        // 3. Siapkan audio terakhir
        yield return new WaitForSeconds(0.2f);

        if (sfxSource != null)
        {
            sfxSource.playOnAwake = false;
            sfxSource.clip?.LoadAudioData();
        }

        if (voiceOverSource != null)
        {
            voiceOverSource.playOnAwake = false;
            // Voice over panjang cukup streaming, tidak perlu preload penuh
        }

        // 4. Sembunyikan loading panel → scene siap dipakai
        if (loadingPanel != null) 
            loadingPanel.SetActive(false);
    }
}