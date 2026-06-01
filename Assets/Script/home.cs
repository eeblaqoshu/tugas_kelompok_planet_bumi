using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class home : MonoBehaviour
{

    [Header("Tombol Utama di Home")]
    public Button btnBacksoundHome; 

    [Header("Panel Popup Lokal (Tarik dari Canvas Home)")]
    public GameObject panelPopupMatikanHome;  
    public GameObject panelPopupHidupkanHome; 

    private AudioSource globalAudioSource;

    void Start()
    {
        // Mencari AudioSource dari objek abadi
        GameObject globalAudioObj = GameObject.Find("Global_Backsound_System");
        if (globalAudioObj != null)
        {
            globalAudioSource = globalAudioObj.GetComponent<AudioSource>();
        }

        // Menyambungkan tombol secara aman tiap kali masuk scene Home
        if (btnBacksoundHome != null)
        {
            btnBacksoundHome.onClick.RemoveAllListeners();
            btnBacksoundHome.onClick.AddListener(KlikTombolBacksoundHome);
        }

        SembunyikanSemuaPopup();
    }

    public void KlikTombolBacksoundHome()
    {
        SembunyikanSemuaPopup();

        if (globalAudioSource != null && globalAudioSource.isPlaying)
        {
            if (panelPopupMatikanHome != null) panelPopupMatikanHome.SetActive(true);
        }
        else
        {
            if (panelPopupHidupkanHome != null) panelPopupHidupkanHome.SetActive(true);
        }
    }

    public void OpsiIyaMatikanHome()
    {
        if (globalAudioSource != null) globalAudioSource.Stop();
        SembunyikanSemuaPopup();
    }

    public void OpsiIyaHidupkanHome()
    {
        if (globalAudioSource != null) globalAudioSource.Play();
        SembunyikanSemuaPopup();
    }

    public void SembunyikanSemuaPopup()
    {
        if (panelPopupMatikanHome != null) panelPopupMatikanHome.SetActive(false);
        if (panelPopupHidupkanHome != null) panelPopupHidupkanHome.SetActive(false);
    }

    public void Credits() {
        SceneManager.LoadScene("Credit");
    }

    public void Mainkan() {
        SceneManager.LoadScene("Mulai");
    }

    public void Instruksi() {
        SceneManager.LoadScene("Instruksi");
    }

    public void Keluar() {
        SceneManager.LoadScene("Exit");
    }
}
