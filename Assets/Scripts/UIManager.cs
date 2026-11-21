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

    [SerializeField] private TeamMember[] teamMembers = new TeamMember[]
    {
        new TeamMember { memberName = "Student Name 1", studentId = "NIM 2100000001" },
        new TeamMember { memberName = "Student Name 2", studentId = "NIM 2100000002" },
        new TeamMember { memberName = "Student Name 3", studentId = "NIM 2100000003" },
        new TeamMember { memberName = "Student Name 4", studentId = "NIM 2100000004" },
        new TeamMember { memberName = "Student Name 5", studentId = "NIM 2100000005" }
    };

    private void Awake()
    {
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

    private void Start()
    {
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
