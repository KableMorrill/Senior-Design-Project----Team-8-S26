using UnityEngine;

[CreateAssetMenu(menuName = "Dialogue/Dialogue Data")]
public class DialogueData : ScriptableObject
{
    /// <summary> All nodes in this dialogue tree. Node 0 is always the entry point. </summary>
    public DialogueNode[] Nodes;
}
