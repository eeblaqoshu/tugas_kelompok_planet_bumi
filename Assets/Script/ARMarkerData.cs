using UnityEngine;
using Vuforia;

public class ARMarkerData : MonoBehaviour
{
    [Header("ID Unik Marker Ini")]
    public string idMarker; 

    [Header("Input Teks Tampilan UI")]
    public string judulObjek;
    [TextArea(3, 10)]
    public string informasiObjek;

    [Header("UI Popup Error")]
    public GameObject panelPopupError;

    // Variabel statis global untuk menandakan apakah aplikasi sedang dijeda/error
    public static bool isPaused = false;

    private ObserverBehaviour mObserverBehaviour;

    void Start()
    {
        mObserverBehaviour = GetComponent<ObserverBehaviour>();
        if (mObserverBehaviour)
        {
            mObserverBehaviour.OnTargetStatusChanged += OnTargetStatusChanged;
        }
    }

    private void OnTargetStatusChanged(ObserverBehaviour behaviour, TargetStatus targetStatus)
    {
        // JIKA APLIKASI SEDANG DIJEDA (POPUP AKTIF), ABAIKAN SEMUA PROSES SCANNING
        if (isPaused) return;

        if (targetStatus.Status == Status.TRACKED || targetStatus.Status == Status.EXTENDED_TRACKED)
        {
            string targetPilihanUser = "";
            if (ARSelectionManager.Instance != null)
            {
                targetPilihanUser = ARSelectionManager.Instance.targetTerpilih;
            }

            // CEK COCOK ATAU TIDAK
            if (idMarker == targetPilihanUser)
            {
                if (ARWindowManager.Instance != null)
                {
                    ARWindowManager.Instance.TampilkanDataObjek(judulObjek, informasiObjek);
                }
                
                if (panelPopupError != null) panelPopupError.SetActive(false);
            }
            else
            {
                // JIKA SALAH SCAN: Kunci sistem dan munculkan popup
                isPaused = true; 

                if (panelPopupError != null)
                {
                    panelPopupError.SetActive(true);
                }
                
                Debug.Log("Sistem Scanning Dikunci karena marker salah.");
            }
        }
        else 
        {
            if (ARWindowManager.Instance != null)
            {
                ARWindowManager.Instance.ResetTampilanUI();
            }
        }
    }

    void OnDestroy()
    {
        if (mObserverBehaviour)
        {
            mObserverBehaviour.OnTargetStatusChanged -= OnTargetStatusChanged;
        }
    }
}