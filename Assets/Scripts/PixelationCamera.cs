using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

[ExecuteAlways]
public class PixelationCamera : MonoBehaviour
{
    [SerializeField] private bool enablePixelation = true;
    [Range(0.1f, 1.0f)]
    [SerializeField] private float pixelScale = 0.5f;

    private UniversalRenderPipelineAsset urpAsset;

    public bool EnablePixelation
    {
        get => enablePixelation;
        set
        {
            enablePixelation = value;
            ApplyPixelation();
        }
    }

    public float PixelScale
    {
        get => pixelScale;
        set
        {
            pixelScale = Mathf.Clamp(value, 0.1f, 1.0f);
            ApplyPixelation();
        }
    }

    private void Awake()
    {
        CleanupLegacyChildren();
        RestoreCameraProperties();
        ApplyPixelation();
    }

    private void OnEnable()
    {
        CleanupLegacyChildren();
        RestoreCameraProperties();
        ApplyPixelation();
    }

    private void OnDisable()
    {
        ResetPixelation();
    }

    private void OnValidate()
    {
        ApplyPixelation();
    }

    private void Update()
    {
        RestoreCameraProperties();
    }

    private void CleanupLegacyChildren()
    {
        Transform child = transform.Find("PixelCaptureCamera");
        if (child != null)
        {
            if (Application.isPlaying) Destroy(child.gameObject);
            else DestroyImmediate(child.gameObject);
        }
    }

    private void RestoreCameraProperties()
    {
        Camera cam = GetComponent<Camera>();
        if (cam != null)
        {
            if (cam.targetTexture != null)
            {
                cam.targetTexture = null;
            }
            if (cam.cullingMask == 0)
            {
                cam.cullingMask = ~0;
            }
            if (cam.clearFlags == CameraClearFlags.Nothing)
            {
                cam.clearFlags = CameraClearFlags.SolidColor;
            }
        }
    }

    public void ApplyPixelation()
    {
        urpAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
        if (urpAsset == null)
        {
            urpAsset = QualitySettings.renderPipeline as UniversalRenderPipelineAsset;
        }

        if (urpAsset != null)
        {
            if (enablePixelation)
            {
                urpAsset.renderScale = pixelScale;
                urpAsset.upscalingFilter = UpscalingFilterSelection.Point;
            }
            else
            {
                urpAsset.renderScale = 1.0f;
                urpAsset.upscalingFilter = UpscalingFilterSelection.Linear;
            }
        }
    }

    public void ResetPixelation()
    {
        if (urpAsset != null)
        {
            urpAsset.renderScale = 1.0f;
            urpAsset.upscalingFilter = UpscalingFilterSelection.Linear;
        }
    }
}
