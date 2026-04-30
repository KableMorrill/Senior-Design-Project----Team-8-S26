using UnityEngine;

/// <summary>
/// The NPC walks back and forth at patrol speed, flipping at edges and walls.
/// Transitions to NPCChaseState when the player enters detection range.
/// </summary>
public class NPCPatrolState : NPCBaseState
{
    public NPCPatrolState(NPCStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {

    }

    public override void Tick(float deltaTime)
    {
        //Check for death (stomped between frames)
        if(_npc.IsDead)
        {
            _stateMachine.SwitchState(new NPCDeathState(_stateMachine));
            return;
        }

        //Check transition to chase
        if(_npc.IsPlayerInDetectionRange())
        {
            _stateMachine.SwitchState(new NPCChaseState(_stateMachine));
            return;
        }

        //Flip at edges, walls, or any solid obstacle (other NPCs, etc.)
        if(_npc.IsEdgeAhead() || _npc.IsBlockedAhead)
        {
            _npc.Flip();
        }
    }

    public override void FixedTick(float fixedDeltaTime)
    {
        _npc.Move(_npc.MoveStats.PatrolSpeed);
    }

    public override void Exit()
    {

    }
}
