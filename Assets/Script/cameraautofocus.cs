using UnityEngine;
using Vuforia;

public class cameraautofocus : MonoBehaviour
{
    void Start()
    {
        VuforiaApplication.Instance.OnVuforiaStarted += OnVuforiaStarted;
    }

        private void OnVuforiaStarted()
    {
        // Mengaktifkan fitur Continuous Autofocus
        bool focusModeSet = VuforiaBehaviour.Instance.CameraDevice.SetFocusMode(FocusMode.FOCUS_MODE_CONTINUOUSAUTO);
        if (!focusModeSet)
        {
            Debug.LogWarning("Gagal mengaktifkan Autofocus. Perangkat mungkin tidak mendukung.");
        }
    }
}
