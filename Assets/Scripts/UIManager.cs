using System;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Serializable]
    public struct TeamMember
    {
        public string memberName;
        public string studentId;
    }

    [SerializeField] private Button primaryActionButton;
    [SerializeField] private TMP_Text primaryActionButtonText;
    [SerializeField] private Button axeActionButton;

    [SerializeField] private TMP_Text growthProgressText;

    [SerializeField] private Button timeCycleButton;
    [SerializeField] private TMP_Text timeCycleButtonText;
    [SerializeField] private DayNightCycleManager dayNightManager;

    [SerializeField] private GameObject creditsPanel;
    [SerializeField] private Button creditsOpenButton;
    [SerializeField] private Button creditsCloseButton;
    [SerializeField] private TMP_Text teamListText;

    [SerializeField] private Button exitButton;

    [Header("Typography")]
    [SerializeField] private TMP_FontAsset headerFontAsset;
    [SerializeField] private TMP_FontAsset captionFontAsset;

    [SerializeField] private TeamMember[] teamMembers = new TeamMember[]
    {
        new TeamMember { memberName = "Edgar Jason Husin", studentId = "245150201111047" },
        new TeamMember { memberName = "Muhammad Alif Hisyam", studentId = "245150207111100" },
        new TeamMember { memberName = "Dave Carnegie Ongsah", studentId = "245150200111070" },
        new TeamMember { memberName = "Chelsea Kimiko Chan", studentId = "245150201111023" }
    };

    private void Awake()
    {
        ApplyFonts();

        if (creditsOpenButton != null)
        {
            creditsOpenButton.onClick.AddListener(OpenCredits);
        }

        if (creditsCloseButton != null)
        {
            creditsCloseButton.onClick.AddListener(CloseCredits);
        }

        if (exitButton != null)
        {
            exitButton.onClick.AddListener(QuitApplication);
        }

        if (timeCycleButton != null)
        {
            timeCycleButton.onClick.AddListener(OnTimeCycleButtonClicked);
        }
    }

    public void ApplyFonts()
    {
        if (captionFontAsset != null)
        {
            if (growthProgressText != null) growthProgressText.font = captionFontAsset;
            if (primaryActionButtonText != null) primaryActionButtonText.font = captionFontAsset;
            if (timeCycleButtonText != null) timeCycleButtonText.font = captionFontAsset;
            if (teamListText != null) teamListText.font = captionFontAsset;
        }
    }

    private void Start()
    {
        SetupPixelButtonsAndSounds();
        PopulateCreditsText();

        if (creditsPanel != null)
        {
            creditsPanel.SetActive(false);
        }

        if (dayNightManager != null)
        {
            dayNightManager.OnTimeChanged += UpdateTimeCycleButtonText;
            UpdateTimeCycleButtonText(dayNightManager.GetTimePeriodName());
        }
    }

    private void SetupPixelButtonsAndSounds()
    {
        Sprite pixelSprite = PixelTextureGenerator.CreatePixelButtonSprite();
        Canvas canvas = GetComponentInParent<Canvas>();
        Button[] allButtons = (canvas != null)
            ? canvas.GetComponentsInChildren<Button>(true)
            : GetComponentsInChildren<Button>(true);

        foreach (Button btn in allButtons)
        {
            if (btn == null) continue;

            Image img = btn.GetComponent<Image>();
            if (img != null)
            {
                img.sprite = pixelSprite;
                img.type = Image.Type.Sliced;
            }

            btn.onClick.AddListener(() =>
            {
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlayButtonClick();
                }
            });
        }
    }

    private void OnDestroy()
    {
        if (dayNightManager != null)
        {
            dayNightManager.OnTimeChanged -= UpdateTimeCycleButtonText;
        }
    }

    public void SetPrimaryButton(string label, bool interactable)
    {
        if (primaryActionButtonText != null)
        {
            primaryActionButtonText.text = label;
        }

        if (primaryActionButton != null)
        {
            primaryActionButton.interactable = interactable;
        }
    }

    public void SetAxeButton(bool interactable)
    {
        if (axeActionButton != null)
        {
            axeActionButton.interactable = interactable;
        }
    }

    public void UpdateGrowthProgress(int currentWater, int maxWater, string stageName)
    {
        if (growthProgressText != null)
        {
            growthProgressText.text = $"Stage: {stageName} ({currentWater}/{maxWater})";
        }
    }

    private void OnTimeCycleButtonClicked()
    {
        if (dayNightManager != null)
        {
            dayNightManager.CycleNextPreset();
        }
    }

    private void UpdateTimeCycleButtonText(string periodName)
    {
        if (timeCycleButtonText != null)
        {
            timeCycleButtonText.text = periodName;
        }
    }

    public void OpenCredits()
    {
        if (creditsPanel != null)
        {
            creditsPanel.SetActive(true);
        }
    }

    public void CloseCredits()
    {
        if (creditsPanel != null)
        {
            creditsPanel.SetActive(false);
        }
    }

    private void PopulateCreditsText()
    {
        if (teamListText == null)
        {
            return;
        }

        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < teamMembers.Length; i++)
        {
            sb.AppendLine($"{i + 1}. {teamMembers[i].memberName} ({teamMembers[i].studentId})");
        }

        teamListText.text = sb.ToString();
    }

    public void SetTeamData(TeamMember[] members)
    {
        if (members == null || members.Length == 0)
        {
            return;
        }

        teamMembers = members;
        PopulateCreditsText();
    }

    public void QuitApplication()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
