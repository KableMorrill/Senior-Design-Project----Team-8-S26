/// <summary>
/// Base class for ranged NPC states. Provides access to
/// the RangedNPCStateMachine and NPCController.
/// </summary>
public abstract class NPCRangedBaseState : HState
{
    protected RangedNPCStateMachine _stateMachine;
    protected NPCController _npc => _stateMachine.NPCController;

    public NPCRangedBaseState(RangedNPCStateMachine stateMachine)
    {
        _stateMachine = stateMachine;
    }
}
