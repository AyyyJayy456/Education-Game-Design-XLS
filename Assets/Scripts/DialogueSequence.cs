using UnityEngine;

[System.Serializable]
public class DialogueLine
{
    public string speakerName;
    public Sprite portrait;
    [TextArea(2, 5)]
    public string text;
}

[CreateAssetMenu(fileName = "T-Cell Rangers Dialogue", menuName = "T-Cell Rangers Dialogue ")]
public class DialogueSequence : ScriptableObject
{
    public bool pauseGameplay = false;
    public bool autoAdvance = false;
    public float autoAdvanceDelay = 3f;
    public DialogueLine[] lines;
}
