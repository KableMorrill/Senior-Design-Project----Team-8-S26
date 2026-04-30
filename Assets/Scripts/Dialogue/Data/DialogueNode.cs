using UnityEngine;

[System.Serializable]
public class DialogueNode
{
    /// <summary> Display name for the speaker (e.g., "Elder", "Merchant"). </summary>
    public string SpeakerName;

    /// <summary> The full text displayed for this node. </summary>
    [TextArea(3, 8)]
    public string Text;

    /// <summary> Characters per second for the typewriter scroll effect. </summary>
    [Range(10, 200)] public float TextSpeed = 40f;

    /// <summary> If populated, choices are shown instead of auto-advancing. </summary>
    public DialogueChoice[] Choices;

    /// <summary> Index of the next node when there are no choices. -1 ends the dialogue. </summary>
    public int NextNodeIndex = -1;
}
