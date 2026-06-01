using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class RPAdjuster : MonoBehaviour
{
    void Awake()
    {
        AdjustQualityByPlatform();
    }

    void AdjustQualityByPlatform()
    {
        var urpAsset = GraphicsSettings.currentRenderPipeline 
                       as UniversalRenderPipelineAsset;

        if (urpAsset == null) return;

        #if UNITY_ANDROID || UNITY_IOS
            // Setting khusus HP
            Camera.main.clearFlags    = CameraClearFlags.SolidColor;
            Camera.main.backgroundColor = new Color(0, 0, 0, 0);
            urpAsset.renderScale          = 0.85f;  // sedikit turun untuk performa
            urpAsset.shadowDistance       = 15f;
            urpAsset.msaaSampleCount      = 2;
            QualitySettings.vSyncCount    = 0;
            Application.targetFrameRate   = 30;     // stabil di HP
            Debug.Log("Mode: Mobile");

        #elif UNITY_STANDALONE || UNITY_EDITOR
            // Setting khusus PC
            urpAsset.renderScale          = 1.0f;
            urpAsset.shadowDistance       = 30f;
            urpAsset.msaaSampleCount      = 4;
            QualitySettings.vSyncCount    = 1;
            Application.targetFrameRate   = 60;
            Debug.Log("Mode: PC");
        #endif
    }
}