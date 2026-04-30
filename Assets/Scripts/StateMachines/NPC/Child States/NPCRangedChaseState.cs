using UnityEngine;

/// <summary>
/// The ranged NPC pursues the player when in the outer half of its detection range.
/// Transitions to attack when the player enters the inner half.
/// </summary>
public class NPCRangedChaseState : NPCRangedBaseState
{
    public NPCRangedChaseState(RangedNPCStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        _npc.FacePlayer();
    }

    public override void Tick(float deltaTime)
    {
        if(_npc.IsDead)
        {
            _stateMachine.SwitchState(new NPCRangedDeathState(_stateMachine));
            return;
        }

        //Player entered attack range — switch to ranged attack
        if(_npc.IsPlayerInAttackRange())
        {
            _stateMachine.SwitchState(new NPCRangedAttackState(_stateMachine));
            return;
        }

        //Player escaped entirely — return to patrol
        if(_npc.HasPlayerEscaped())
        {
            _stateMachine.SwitchState(new NPCRangedPatrolState(_stateMachine));
            return;
        }

        _npc.FacePlayer();
    }

    public override void FixedTick(float fixedDeltaTime)
    {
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
