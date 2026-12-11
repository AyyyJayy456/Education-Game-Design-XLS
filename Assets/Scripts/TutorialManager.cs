using System.Collections;
using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    [Header("Tutorial Dialogue Sequences")]
    public DialogueSequence introMovePrompt;      // Welcome + WASD move prompt
    public DialogueSequence aimPrompt;            // "Satisfactory..." + mouse aim prompt
    public DialogueSequence shootPrompt;          // "Excellent..." + shoot practice cell prompt
    public DialogueSequence immunoShotPrompt;     // Immuno Shot ('E' key) practice prompt
    public DialogueSequence bigCellPuzzlePrompt;  // "Excellent job! Oh wow. How did it get here?..."
    public DialogueSequence retryPrompt;          // Optional: "It slipped past you! Try again, soldier."
    public DialogueSequence tutorialComplete;     // "Excellent work! This marks your completion... Dismissed."

    [Header("Tutorial Targets & Spawn Location")]
    public GameObject practiceLeukemiaPrefab;
    public GameObject bigLeukemiaPrefab;
    [Tooltip("Place this transform at the TOP edge of the screen so cells have full travel distance")]
    public Transform topSpawnPoint;
    [Tooltip("Seconds to let the big cell drift onto screen before Captain GE speaks")]
    public float entryDriftTime = 1.2f;

    [Header("References")]
    public GameManager gameManager;

    [Header("Input Thresholds")]
    public float requiredMoveTime = 0.5f;
    public float requiredMouseDelta = 25f;

    private void Start()
    {
        if (gameManager == null)
            gameManager = FindObjectOfType<GameManager>();

        StartCoroutine(RunTutorialRoutine());
    }

    private IEnumerator RunTutorialRoutine()
    {
        yield return null;

        // --- STEP 1: Intro + Move Prompt ---
        yield return PlayAndWaitForDialogue(introMovePrompt);

        float moveTimer = 0f;
        while (moveTimer < requiredMoveTime)
        {
            if (Mathf.Abs(Input.GetAxisRaw("Horizontal")) > 0.1f ||
                Mathf.Abs(Input.GetAxisRaw("Vertical")) > 0.1f)
            {
                moveTimer += Time.deltaTime;
            }
            yield return null;
        }

        // --- STEP 2: Aim Prompt ---
        yield return PlayAndWaitForDialogue(aimPrompt);

        Vector3 lastMousePos = Input.mousePosition;
        float totalMouseMoved = 0f;
        while (totalMouseMoved < requiredMouseDelta)
        {
            totalMouseMoved += Vector3.Distance(Input.mousePosition, lastMousePos);
            lastMousePos = Input.mousePosition;
            yield return null;
        }

        // --- STEP 3: Practice Cell (Standard Shot) ---
        yield return PlayAndWaitForDialogue(shootPrompt);
        yield return SpawnAndWaitForDefeat(practiceLeukemiaPrefab, playIntroBeforeCombat: false);

        // --- STEP 3B: Practice Cell (Immuno Shot 'E' Key) ---
        yield return PlayAndWaitForDialogue(immunoShotPrompt);
        yield return SpawnAndWaitForDefeat(practiceLeukemiaPrefab, playIntroBeforeCombat: false);

        // --- STEP 4: Big Leukemia Cell (Appears first -> Dialogue -> Respawns if breached) ---
        yield return SpawnAndWaitForDefeat(bigLeukemiaPrefab, playIntroBeforeCombat: true);

        // --- STEP 5: Final Tutorial Dialogue + Victory Panel ---
        yield return PlayAndWaitForDialogue(tutorialComplete);

        if (gameManager != null)
        {
            gameManager.ForceTutorialVictory();
        }
    }

    private IEnumerator SpawnAndWaitForDefeat(GameObject prefab, bool playIntroBeforeCombat)
    {
        bool defeated = false;
        bool isFirstSpawn = true;

        while (!defeated)
        {
            GameObject cell = Instantiate(prefab, topSpawnPoint.position, Quaternion.identity);
            EnemyMovement movement = cell.GetComponent<EnemyMovement>();

            // On first spawn of the big cell, let it drift into view first, then pause for Captain GE's lines
            if (playIntroBeforeCombat && isFirstSpawn)
            {
                isFirstSpawn = false;
                yield return new WaitForSeconds(entryDriftTime);
                yield return PlayAndWaitForDialogue(bigCellPuzzlePrompt);
            }

            // Wait until the cell is either destroyed by the player OR breaches the bottom
            while (cell != null)
            {
                if (movement != null && movement.wasBreached)
                    break;
                yield return null;
            }

            if (movement == null || !movement.wasBreached)
            {
                defeated = true;
            }
            else
            {
                if (retryPrompt != null)
                    yield return PlayAndWaitForDialogue(retryPrompt);
                else
                    yield return new WaitForSeconds(0.5f);
            }
        }
    }

    private IEnumerator PlayAndWaitForDialogue(DialogueSequence sequence)
    {
        if (sequence == null || DialogueV2.Instance == null) yield break;

        bool finished = false;
        void OnFinished() => finished = true;

        DialogueV2.Instance.onDialogStop.AddListener(OnFinished);
        DialogueV2.Instance.PlaySequence(sequence);

        yield return new WaitUntil(() => finished);

        DialogueV2.Instance.onDialogStop.RemoveListener(OnFinished);
    }
}