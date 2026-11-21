using System;
using UnityEngine;

public class DayNightCycleManager : MonoBehaviour
{
    [SerializeField] private Light directionalLight;
    [SerializeField] private Camera targetCamera;
    [SerializeField] private GameObject starField;

    [SerializeField] private float timeOfDay = 12f;
    [SerializeField] private float daySpeed = 0.4f;
    [SerializeField] private bool autoCycle = true;

    private readonly Color morningSunColor = new Color(1.0f, 0.82f, 0.62f);
    private readonly Color noonSunColor = new Color(1.0f, 0.98f, 0.92f);
    private readonly Color sunsetSunColor = new Color(1.0f, 0.48f, 0.22f);
    private readonly Color nightSunColor = new Color(0.28f, 0.40f, 0.68f);

    private readonly Color morningSkyColor = new Color(0.46f, 0.62f, 0.78f);
    private readonly Color noonSkyColor = new Color(0.28f, 0.48f, 0.60f);
    private readonly Color sunsetSkyColor = new Color(0.68f, 0.36f, 0.38f);
    private readonly Color nightSkyColor = new Color(0.04f, 0.06f, 0.14f);

    private string lastReportedPeriod = "";

    public float TimeOfDay => timeOfDay;
    public bool AutoCycle => autoCycle;

    public event Action<string> OnTimeChanged;

    private void Awake()
    {
        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }

        if (directionalLight == null)
        {
            Light[] lights = FindObjectsByType<Light>(FindObjectsSortMode.None);
            for (int i = 0; i < lights.Length; i++)
            {
                if (lights[i].type == LightType.Directional)
                {
                    directionalLight = lights[i];
                    break;
                }
            }
        }
    }

    private void Start()
    {
        ApplyLighting();
        CheckAndNotifyPeriodChange(true);
    }

    private void Update()
    {
        if (autoCycle)
        {
            timeOfDay = (timeOfDay + Time.deltaTime * daySpeed) % 24f;
            ApplyLighting();
            CheckAndNotifyPeriodChange(false);
        }

        AnimateStars();
    }

    private void CheckAndNotifyPeriodChange(bool force)
    {
        string currentPeriod = GetTimePeriodName();
        if (force || currentPeriod != lastReportedPeriod)
        {
            lastReportedPeriod = currentPeriod;
            OnTimeChanged?.Invoke(currentPeriod);
        }
    }

    public void SetTimeOfDay(float hour)
    {
        timeOfDay = Mathf.Clamp(hour, 0f, 24f) % 24f;
        ApplyLighting();
        CheckAndNotifyPeriodChange(true);
    }

    public void SetAutoCycle(bool enabled)
    {
        autoCycle = enabled;
        CheckAndNotifyPeriodChange(true);
    }

    public void CycleNextPreset()
    {
        if (timeOfDay >= 5f && timeOfDay < 10f)
        {
            autoCycle = false;
            SetTimeOfDay(12f);
        }
        else if (timeOfDay >= 10f && timeOfDay < 16f)
        {
            autoCycle = false;
            SetTimeOfDay(17.5f);
        }
        else if (timeOfDay >= 16f && timeOfDay < 19.5f)
        {
            autoCycle = false;
            SetTimeOfDay(22.5f);
        }
        else if (timeOfDay >= 19.5f || timeOfDay < 5f)
        {
            if (!autoCycle)
            {
                autoCycle = true;
                SetTimeOfDay(7f);
            }
            else
            {
                autoCycle = false;
                SetTimeOfDay(7f);
            }
        }
        else
        {
            autoCycle = true;
        }

        CheckAndNotifyPeriodChange(true);
    }

    public string GetTimePeriodName()
    {
        string baseName;
        if (timeOfDay >= 5f && timeOfDay < 10f)
        {
            baseName = "Morning";
        }
        else if (timeOfDay >= 10f && timeOfDay < 16f)
        {
            baseName = "Afternoon";
        }
        else if (timeOfDay >= 16f && timeOfDay < 19.5f)
        {
            baseName = "Sunset";
        }
        else
        {
            baseName = "Night";
        }

        return autoCycle ? $"{baseName} [Auto]" : $"{baseName} [Manual]";
    }

    public void ApplyLighting()
    {
        float sunAngle = (timeOfDay / 24f) * 360f - 90f;
        if (directionalLight != null)
        {
            directionalLight.transform.rotation = Quaternion.Euler(sunAngle, -35f, 0f);
        }

        Color currentSunColor;
        Color currentSkyColor;
        float currentIntensity;

        if (timeOfDay >= 5f && timeOfDay < 8f)
        {
            float t = (timeOfDay - 5f) / 3f;
            currentSunColor = Color.Lerp(morningSunColor, noonSunColor, t);
            currentSkyColor = Color.Lerp(morningSkyColor, noonSkyColor, t);
            currentIntensity = Mathf.Lerp(0.85f, 1.35f, t);
        }
        else if (timeOfDay >= 8f && timeOfDay < 16f)
        {
            currentSunColor = noonSunColor;
            currentSkyColor = noonSkyColor;
            currentIntensity = 1.35f;
        }
        else if (timeOfDay >= 16f && timeOfDay < 19f)
        {
            float t = (timeOfDay - 16f) / 3f;
            currentSunColor = Color.Lerp(noonSunColor, sunsetSunColor, t);
            currentSkyColor = Color.Lerp(noonSkyColor, sunsetSkyColor, t);
            currentIntensity = Mathf.Lerp(1.35f, 0.90f, t);
        }
        else if (timeOfDay >= 19f && timeOfDay < 21f)
        {
            float t = (timeOfDay - 19f) / 2f;
            currentSunColor = Color.Lerp(sunsetSunColor, nightSunColor, t);
            currentSkyColor = Color.Lerp(sunsetSkyColor, nightSkyColor, t);
            currentIntensity = Mathf.Lerp(0.90f, 0.22f, t);
        }
        else if (timeOfDay >= 21f || timeOfDay < 4.5f)
        {
            currentSunColor = nightSunColor;
            currentSkyColor = nightSkyColor;
            currentIntensity = 0.20f;
        }
        else
        {
            float t = (timeOfDay - 4.5f) / 0.5f;
            currentSunColor = Color.Lerp(nightSunColor, morningSunColor, t);
            currentSkyColor = Color.Lerp(nightSkyColor, morningSkyColor, t);
            currentIntensity = Mathf.Lerp(0.20f, 0.85f, t);
        }

        if (directionalLight != null)
        {
            directionalLight.color = currentSunColor;
            directionalLight.intensity = currentIntensity;
        }

        if (targetCamera != null)
        {
            targetCamera.backgroundColor = currentSkyColor;
        }

        RenderSettings.fogColor = currentSkyColor;
        RenderSettings.ambientLight = currentSkyColor * (currentIntensity * 0.6f);

        bool showStars = timeOfDay >= 19f || timeOfDay <= 5f;
        if (starField != null && starField.activeSelf != showStars)
        {
            starField.SetActive(showStars);
        }
    }

    private void AnimateStars()
    {
        if (starField == null || !starField.activeSelf)
        {
            return;
        }

        float twinkle = 0.85f + Mathf.Sin(Time.time * 3.5f) * 0.15f;
        starField.transform.localScale = Vector3.one * twinkle;
    }
}
