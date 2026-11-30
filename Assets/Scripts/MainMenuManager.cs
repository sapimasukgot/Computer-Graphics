using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    [Header("Menu UI")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private CanvasGroup menuCanvasGroup;
    [SerializeField] private Button playButton;
    [SerializeField] private Image logoImage;

    [Header("Gameplay UI to Reveal")]
    [SerializeField] private GameObject topBarPanel;
    [SerializeField] private GameObject bottomDockPanel;
    [SerializeField] private GameObject dialoguePanel;

    [Header("Camera Configuration")]
    [SerializeField] private Camera targetCamera;
    [SerializeField] private Vector3 menuCameraPosition = new Vector3(-4.5f, 4.2f, -10.5f);
    [SerializeField] private Vector3 menuCameraRotation = new Vector3(16f, 15f, 0f);
    [SerializeField] private Vector3 gameCameraPosition = new Vector3(-0.25f, 2.9f, -6.2f);
    [SerializeField] private Vector3 gameCameraRotation = new Vector3(13f, 2f, 0f);
    [SerializeField] private float transitionDuration = 1.8f;

    [Header("Managers")]
    [SerializeField] private TreeSimulationManager treeSimulationManager;

    private bool hasGameStarted = false;

    private void Awake()
    {
        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }

        // Position camera initially at scenic menu overview
        if (targetCamera != null)
        {
            targetCamera.transform.position = menuCameraPosition;
            targetCamera.transform.rotation = Quaternion.Euler(menuCameraRotation);
        }

        if (playButton != null)
        {
            playButton.onClick.AddListener(OnPlayButtonClicked);
        }

        // Initially hide gameplay UI until PLAY is clicked
        if (topBarPanel != null) topBarPanel.SetActive(false);
        if (bottomDockPanel != null) bottomDockPanel.SetActive(false);
        if (dialoguePanel != null) dialoguePanel.SetActive(false);

        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
        if (menuCanvasGroup != null) menuCanvasGroup.alpha = 1f;
    }

    private void Start()
    {
        // Start playing meadow BGM continuously
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayBGM();
        }
    }

    public void OnPlayButtonClicked()
    {
        if (hasGameStarted) return;
        hasGameStarted = true;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }

        StartCoroutine(PlayTransitionSequence());
    }

    private IEnumerator PlayTransitionSequence()
    {
        if (playButton != null)
        {
            playButton.interactable = false;
        }

        Vector3 startPos = (targetCamera != null) ? targetCamera.transform.position : menuCameraPosition;
        Quaternion startRot = (targetCamera != null) ? targetCamera.transform.rotation : Quaternion.Euler(menuCameraRotation);
        Quaternion targetRot = Quaternion.Euler(gameCameraRotation);

        float elapsed = 0f;

        while (elapsed < transitionDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / transitionDuration);
            // Smooth ease in and ease out
            float smoothT = Mathf.SmoothStep(0f, 1f, t);

            if (targetCamera != null)
            {
                targetCamera.transform.position = Vector3.Lerp(startPos, gameCameraPosition, smoothT);
                targetCamera.transform.rotation = Quaternion.Slerp(startRot, targetRot, smoothT);
            }

            if (menuCanvasGroup != null)
            {
                menuCanvasGroup.alpha = Mathf.Lerp(1f, 0f, t * 1.6f);
            }

            yield return null;
        }

        if (targetCamera != null)
        {
            targetCamera.transform.position = gameCameraPosition;
            targetCamera.transform.rotation = targetRot;
        }

        if (mainMenuPanel != null)
        {
            mainMenuPanel.SetActive(false);
        }

        // Activate gameplay HUD
        if (topBarPanel != null) topBarPanel.SetActive(true);
        if (bottomDockPanel != null) bottomDockPanel.SetActive(true);
        if (dialoguePanel != null) dialoguePanel.SetActive(true);

        // Start tree simulation intro sequence
        if (treeSimulationManager != null)
        {
            treeSimulationManager.StartGameIntro();
        }
    }
}
