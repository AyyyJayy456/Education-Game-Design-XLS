using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class DialogueV2 : MonoBehaviour
{
    public static DialogueV2 Instance { get; private set; }
    public static bool IsDialogueActive => Instance != null && Instance.gameObject.activeInHierarchy;

    [Header("UI Elements")]
    public TextMeshProUGUI textComponent;
    public TextMeshProUGUI speakerText;
    public Image portraitImage; // hook up your RPG portrait UI Image here
    public float textSpeed = 0.04f;
    public UnityEvent onDialogStop;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip speechBlip;

    private DialogueSequence currentSequence;
    private int index;
    private Coroutine typingCoroutine;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        gameObject.SetActive(false);
    }

    void Update()
    {
        if (currentSequence == null) return;

        if (Input.GetMouseButtonDown(0))
        {
            string targetText = currentSequence.lines[index].text;

            if (textComponent.text == targetText)
            {
                NextLine();
            }
            else
            {
                if (typingCoroutine != null) StopCoroutine(typingCoroutine);
                textComponent.text = targetText;
            }
        }
    }

    public void PlaySequence(DialogueSequence sequence)
    {
        if (sequence == null || sequence.lines.Length == 0) return;

        if (typingCoroutine != null) StopCoroutine(typingCoroutine);

        currentSequence = sequence;
        index = 0;
        gameObject.SetActive(true);

        if (currentSequence.pauseGameplay)
            Time.timeScale = 0f;

        StartCurrentLine();
    }

    private void StartCurrentLine()
    {
        textComponent.text = string.Empty;

        if (speakerText != null)
            speakerText.text = currentSequence.lines[index].speakerName;

        if (portraitImage != null)
        {
            Sprite p = currentSequence.lines[index].portrait;
            portraitImage.sprite = p;
            portraitImage.enabled = (p != null);
        }

        typingCoroutine = StartCoroutine(TypeLine());
    }

    IEnumerator TypeLine()
    {
        string lineText = currentSequence.lines[index].text;

        foreach (char c in lineText)
        {
            textComponent.text += c;

            if (audioSource != null && speechBlip != null)
                audioSource.PlayOneShot(speechBlip);

            yield return new WaitForSecondsRealtime(textSpeed);
        }
    }

    void NextLine()
    {
        if (index < currentSequence.lines.Length - 1)
        {
            index++;
            StartCurrentLine();
        }
        else
        {
            if (!PauseManager.isPaused)
                Time.timeScale = 1f;

            currentSequence = null;
            gameObject.SetActive(false); // Deactivate BEFORE invoking callbacks
            onDialogStop?.Invoke();
        }
    }
}