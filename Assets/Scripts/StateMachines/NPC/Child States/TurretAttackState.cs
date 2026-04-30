using UnityEngine;

/// <summary>
/// The turret faces the player and fires projectiles on a cooldown.
/// Returns to TurretIdleState when the player leaves the lose-aggro range.
/// </summary>
public class TurretAttackState : TurretBaseState
{
    private float _fireCooldownTimer;

    public TurretAttackState(TurretStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        _turret.FacePlayer();

        //Fire immediately on entering attack state
        _fireCooldownTimer = 0f;
    }

    public override void Tick(float deltaTime)
    {
        //Player escaped — return to idle
        if(_turret.HasPlayerEscaped())
        {
            _stateMachine.SwitchState(new TurretIdleState(_stateMachine));
            return;
        }

        _turret.FacePlayer();

        //Fire on cooldown
        _fireCooldownTimer -= deltaTime;
        if(_fireCooldownTimer <= 0f)
        {
            _turret.FireProjectileAtPlayer();
            _fireCooldownTimer = _turret.MoveStats.FireCooldown;
        }
    }

    public override void FixedTick(float fixedDeltaTime)
    {
    }

    public override void Exit()
    {
    }
}
