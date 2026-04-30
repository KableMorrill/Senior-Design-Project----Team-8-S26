using UnityEngine;

/// <summary>
/// Patrol state for the ranged NPC. Identical behavior to NPCPatrolState
/// but transitions into the ranged chase/attack flow.
/// </summary>
public class NPCRangedPatrolState : NPCRangedBaseState
{
    public NPCRangedPatrolState(RangedNPCStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {

    }

    public override void Tick(float deltaTime)
    {
        if(_npc.IsDead)
        {
            _stateMachine.SwitchState(new NPCRangedDeathState(_stateMachine));
            return;
        }

        //Player detected — decide chase or attack based on distance
        if(_npc.IsPlayerInDetectionRange())
        {
            if(_npc.IsPlayerInAttackRange())
            {
                _stateMachine.SwitchState(new NPCRangedAttackState(_stateMachine));
            }
            else
            {
                _stateMachine.SwitchState(new NPCRangedChaseState(_stateMachine));
            }
            return;
        }

        //Flip at edges, walls, or solid obstacles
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
