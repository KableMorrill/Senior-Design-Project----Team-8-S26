using UnityEngine;

/// <summary>
/// State machine for the ranged NPC variant.
/// Uses NPCController for shared logic but starts in its own patrol state
/// so it transitions into ranged-specific chase and attack states.
/// </summary>
public class RangedNPCStateMachine : HStateMachine
{
    public NPCController NPCController { get; private set; }

    private void Awake()
    {
        NPCController = GetComponent<NPCController>();
    }

    void Start()
    {
        SwitchState(new NPCRangedPatrolState(this));
    }
}
