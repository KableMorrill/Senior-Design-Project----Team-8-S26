using UnityEngine;

/// <summary>
/// Manages the NPC's states and gives all NPC states access to the NPCController.
/// </summary>
public class NPCStateMachine : HStateMachine
{
    public NPCController NPCController { get; private set; }

    private void Awake()
    {
        NPCController = GetComponent<NPCController>();
    }

    void Start()
    {
        //Switch to the starting state upon starting the game
        SwitchState(new NPCPatrolState(this));
    }
}
