/// <summary>
/// This base class is used to ensure all NPC states have access to
/// the NPCStateMachine (and subsequently NPCController).
/// </summary>
public abstract class NPCBaseState : HState
{
    protected NPCStateMachine _stateMachine;
    protected NPCController _npc => _stateMachine.NPCController;

    public NPCBaseState(NPCStateMachine stateMachine)
    {
        _stateMachine = stateMachine;
    }
}
