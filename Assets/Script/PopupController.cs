using UnityEngine;

public class PopupController : MonoBehaviour
{
    [Header("Tarik Objek Panel Popup Error Ke Sini")]
    public GameObject panelPopupError;

    public void TutupPopupDanNyalakanKamera()
    {
        if (panelPopupError != null)
        {
            panelPopupError.SetActive(false);
        }

        // Buka kembali kunci scanning agar kamera merespons marker lagi
        ARMarkerData.isPaused = false;
        Debug.Log("Sistem Scanning Aktif Kembali.");
    }
}