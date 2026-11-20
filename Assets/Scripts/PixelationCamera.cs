using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Native URP 3D Pixelated / Retro Low-Resolution Controller.
/// Uses URP's built-in RenderScale downsampling with Point Filtering (nearest neighbor)
/// for zero-overhead, 100% artifact-free, rock-solid retro 3D pixel visuals.
/// </summary>
[ExecuteAlways]
public class PixelationCamera : MonoBehaviour
{
    [Header("Retro Pixelation Settings (URP Native)")]
    [Tooltip("Enable 3D Pixelated Retro rendering")]
    [SerializeField] private bool enablePixelation = true;

    [Tooltip("Internal render resolution scale (0.5 = crisp retro indie look)")]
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
                cam.cullingMask = ~0; // Render all layers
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
