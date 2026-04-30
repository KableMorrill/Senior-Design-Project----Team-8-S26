using UnityEngine;

/// <summary>
/// Manages the hopper NPC's states. This enemy moves by jumping in bursts.
/// Extends NPCStateMachine so all NPC states can reference it via NPCBaseState.
/// </summary>
public class HopperNPCStateMachine : NPCStateMachine
{
    new void Start()
    {
        SwitchState(new NPCHopperIdleState(this));
    }
}
