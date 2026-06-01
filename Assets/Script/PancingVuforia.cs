using UnityEngine;
using Vuforia;
using System;

public class PancingVuforia : MonoBehaviour
{
    private bool sudahDiinisialisasi = false;

    void Start()
    {
        if (VuforiaApplication.Instance == null)
        {
            Debug.LogError("[PancingVuforia] EROR: VuforiaApplication.Instance NULL saat Start()!");
            return;
        }

        VuforiaApplication.Instance.OnVuforiaStarted += OnVuforiaEngineStarted;
        Debug.Log("[PancingVuforia] Event listener terdaftar, menunggu Vuforia siap...");
    }

    private void OnVuforiaEngineStarted()
    {
        if (sudahDiinisialisasi) return;
        sudahDiinisialisasi = true;

        Debug.Log("=========================================");
        Debug.Log("[PancingVuforia] Vuforia Engine siap.");

        try
        {
            // Cek VuforiaBehaviour
            if (VuforiaBehaviour.Instance == null)
            {
                Debug.LogError("[PancingVuforia] EROR: VuforiaBehaviour tidak ditemukan di scene!");
                return;
            }

            // ✅ Vuforia 11.x - gunakan VuforiaApplication untuk cek status kamera
            var vuforiaApp = VuforiaApplication.Instance;

            if (vuforiaApp == null)
            {
                Debug.LogError("[PancingVuforia] EROR: VuforiaApplication NULL.");
                return;
            }

            // ✅ Cek apakah Vuforia sudah running (pengganti IsActive())
            if (vuforiaApp.IsRunning)
            {
                Debug.Log("<color=green>[PancingVuforia] Vuforia sudah berjalan, kamera aktif.</color>");
            }
            else
            {
                Debug.LogWarning("[PancingVuforia] Vuforia belum running sepenuhnya.");
            }

            // ✅ Cek CameraDevice via cara baru Vuforia 11.x
            var kamera = VuforiaBehaviour.Instance.CameraDevice;

            if (kamera == null)
            {
                Debug.LogError("[PancingVuforia] EROR: CameraDevice NULL.\n" +
                               "Vuforia gagal membaca hardware kamera.");
                return;
            }

            // ✅ IsActive sekarang property, bukan method
            if (kamera.IsActive)
            {
                Debug.Log("<color=green>[PancingVuforia] Kamera sudah aktif.</color>");
            }
            else
            {
                Debug.LogError("[PancingVuforia] Kamera tidak aktif!\n" +
                               "Kemungkinan penyebab:\n" +
                               "- Izin kamera belum diberikan\n" +
                               "- Kamera dipakai aplikasi lain\n" +
                               "- Driver kamera bermasalah");
            }
        }
        catch (Exception ex)
        {
            Debug.LogError("[PancingVuforia] CRASH saat cek kamera!\n" +
                           "Pesan  : " + ex.Message + "\n" +
                           "Sumber : " + ex.StackTrace);
        }
        finally
        {
            Debug.Log("=========================================");
        }
    }

    private void OnDestroy()
    {
        if (VuforiaApplication.Instance != null)
        {
            VuforiaApplication.Instance.OnVuforiaStarted -= OnVuforiaEngineStarted;
        }
    }
}