using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogueManager : MonoBehaviour
{
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TMP_Text speakerText;
    [SerializeField] private TMP_Text bodyText;
    [SerializeField] private Button nextButton;
    [SerializeField] private TMP_Text nextButtonText;
    [SerializeField] private float typingSpeed = 0.024f;

    private Coroutine typingCoroutine;
    private bool isTyping = false;
    private string fullCurrentText = "";
    private Action currentOnCompleteCallback;

    public bool IsDialogueActive => dialoguePanel != null && dialoguePanel.activeSelf;

    private void Awake()
    {
        if (nextButton != null)
        {
            nextButton.onClick.AddListener(OnNextButtonClicked);
        }
    }

    private void Start()
    {
        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);
        }
    }

    public void ShowDialogue(string speaker, string message, Action onComplete = null)
    {
        if (dialoguePanel == null || bodyText == null)
        {
            onComplete?.Invoke();
            return;
        }

        currentOnCompleteCallback = onComplete;
        fullCurrentText = message;

        if (speakerText != null)
        {
            speakerText.text = speaker;
        }

        dialoguePanel.SetActive(true);

        if (nextButtonText != null)
        {
            nextButtonText.text = "Lewati >>";
        }

        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }

        typingCoroutine = StartCoroutine(TypeMessageRoutine(message));
    }

    public void HideDialogue()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
        }

        isTyping = false;

        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);
        }

        Action callback = currentOnCompleteCallback;
        currentOnCompleteCallback = null;
        callback?.Invoke();
    }

    public void OnNextButtonClicked()
    {
        if (isTyping)
        {
            if (typingCoroutine != null)
            {
                StopCoroutine(typingCoroutine);
                typingCoroutine = null;
            }

            bodyText.text = fullCurrentText;
            isTyping = false;

            if (nextButtonText != null)
            {
                nextButtonText.text = "Tutup [X]";
            }
        }
        else
        {
            HideDialogue();
        }
    }

    private IEnumerator TypeMessageRoutine(string message)
    {
        isTyping = true;
        bodyText.text = "";

        for (int i = 0; i < message.Length; i++)
        {
            bodyText.text += message[i];
            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
        typingCoroutine = null;

        if (nextButtonText != null)
        {
            nextButtonText.text = "Tutup [X]";
        }
    }
}
