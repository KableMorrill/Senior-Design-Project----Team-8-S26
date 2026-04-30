using UnityEngine;

/// <summary>
/// The ranged NPC stops and fires arcing projectiles at the player
/// while the player remains within the inner half of detection range.
/// </summary>
public class NPCRangedAttackState : NPCRangedBaseState
{
    public NPCRangedAttackState(RangedNPCStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        _npc.Stop();
        _npc.FacePlayer();
    }

    public override void Tick(float deltaTime)
    {
        if(_npc.IsDead)
        {
            _stateMachine.SwitchState(new NPCRangedDeathState(_stateMachine));
            return;
        }

        //Player moved to outer half — resume chasing
        if(!_npc.IsPlayerInAttackRange() && _npc.IsPlayerInDetectionRange())
        {
            _stateMachine.SwitchState(new NPCRangedChaseState(_stateMachine));
            return;
        }

        //Player escaped entirely — return to patrol
        if(_npc.HasPlayerEscaped())
        {
            _stateMachine.SwitchState(new NPCRangedPatrolState(_stateMachine));
            return;
        }

        _npc.FacePlayer();

        //Fire on cooldown (timer lives on the controller so it persists across state changes)
        _npc.FireCooldownTimer -= deltaTime;
        if(_npc.FireCooldownTimer <= 0f)
        {
            _npc.FireProjectileAtPlayer();
            _npc.FireCooldownTimer = _npc.MoveStats.FireCooldown;
        }
    }

    public override void FixedTick(float fixedDeltaTime)
    {
        //Stay still while attacking
        _npc.Stop();
    }

    public override void Exit()
    {

    }
}
