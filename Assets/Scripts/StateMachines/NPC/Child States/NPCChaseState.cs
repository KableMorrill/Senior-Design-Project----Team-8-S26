using UnityEngine;

/// <summary>
/// The NPC pursues the player at an increased speed.
/// Stops at edges to avoid falling off platforms.
/// Returns to patrol when the player escapes aggro range.
/// </summary>
public class NPCChaseState : NPCBaseState
{
    public NPCChaseState(NPCStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        _npc.FacePlayer();
    }

    public override void Tick(float deltaTime)
    {
        //Check for death (stomped between frames)
        if(_npc.IsDead)
        {
            _stateMachine.SwitchState(new NPCDeathState(_stateMachine));
            return;
        }

        //Return to patrol if the player has moved out of aggro range
        if(_npc.HasPlayerEscaped())
        {
            _stateMachine.SwitchState(new NPCPatrolState(_stateMachine));
            return;
        }

        //Always face the player while chasing
        _npc.FacePlayer();
    }

    public override void FixedTick(float fixedDeltaTime)
    {
        //Stop at edges instead of walking off, stop when blocked by walls or other entities
        if(_npc.IsEdgeAhead() || _npc.IsBlockedAhead)
        {
            _npc.Stop();
        }
        else
        {
            _npc.Move(_npc.MoveStats.ChaseSpeed);
        }
    }

    public override void Exit()
    {

    }
}
