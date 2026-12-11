using UnityEngine;
using System.Collections.Generic;

public class WirePuzzleManager : MonoBehaviour
{
    public static WirePuzzleManager Instance;

    [Header("Panels")]
    public GameObject puzzlePanel;

    [Header("Difficulty Settings")]
    [Tooltip("Set to 1 for Tutorial, Level 1, and Level 2. Set to 2 for Level 3 and Level 4.")]
    [Range(1, 2)]
    public int requiredReceptors = 1;

    [Header("Nodes")]
    public List<WireNode> originNodes = new List<WireNode>();
    public List<WireNode> targetNodes = new List<WireNode>();

    private CancerReceptor currentReceptor;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        puzzlePanel.SetActive(false);
    }

    public void OpenPuzzle(CancerReceptor receptorSource)
    {
        currentReceptor = receptorSource;

        // Freeze physics & normal delta time
        Time.timeScale = 0f;

        int activeCount = Mathf.Clamp(requiredReceptors, 1, Mathf.Min(originNodes.Count, targetNodes.Count));

        // Reset and show only the active receptor nodes for this level
        for (int i = 0; i < originNodes.Count; i++)
        {
            if (originNodes[i] == null) continue;
            bool isActive = i < activeCount;
            originNodes[i].gameObject.SetActive(isActive);
            originNodes[i].ResetWire();
        }

        for (int i = 0; i < targetNodes.Count; i++)
        {
            if (targetNodes[i] == null) continue;
            bool isActive = i < activeCount;
            targetNodes[i].gameObject.SetActive(isActive);
            targetNodes[i].ResetWire();
        }

        puzzlePanel.SetActive(true);
    }

    public void CheckCompletion()
    {
        int activeCount = Mathf.Clamp(requiredReceptors, 1, originNodes.Count);

        for (int i = 0; i < activeCount; i++)
        {
            if (originNodes[i] != null && !originNodes[i].isConnected)
                return; // Still incomplete
        }

        // All active receptor nodes for this level are connected
        OnPuzzleComplete();
    }

    private void OnPuzzleComplete()
    {
        puzzlePanel.SetActive(false);

        // Resume gameplay
        Time.timeScale = 1f;

        if (currentReceptor != null)
        {
            currentReceptor.OnPuzzleSolved();
        }
    }
}