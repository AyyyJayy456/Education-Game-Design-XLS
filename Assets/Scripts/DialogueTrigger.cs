using UnityEngine;

public class DialogueTrigger : MonoBehaviour
{
    [Header("Dialogue Setup")]
    public DialogueSequence sequence;
    public bool triggerOnce = true;

    private bool hasTriggered = false;

    public bool playOnStart = true;

    private void Start()
    {
        if (playOnStart)
        {
            TriggerDialogue();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            TriggerDialogue();
        }
    }

    public void TriggerDialogue()
    {
        if (triggerOnce && hasTriggered) return;
        if (sequence == null || DialogueV2.Instance == null) return;

        hasTriggered = true;
        DialogueV2.Instance.PlaySequence(sequence);
    }
}