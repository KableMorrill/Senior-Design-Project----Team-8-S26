[System.Serializable]
public class DialogueChoice
{
    /// <summary> The text shown to the player for this choice. </summary>
    public string ChoiceText;

    /// <summary> Index of the DialogueNode this choice leads to. </summary>
    public int TargetNodeIndex;
}
