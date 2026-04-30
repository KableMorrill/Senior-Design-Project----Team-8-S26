using UnityEngine;

/// <summary>
/// The turret scans for the player. When the player enters detection range,
/// transitions to TurretAttackState.
/// </summary>
public class TurretIdleState : TurretBaseState
{
    public TurretIdleState(TurretStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
    }

    public override void Tick(float deltaTime)
    {
        if(_turret.IsPlayerInDetectionRange())
        {
            _stateMachine.SwitchState(new TurretAttackState(_stateMachine));
        }
    }

    public override void FixedTick(float fixedDeltaTime)
    {
    }

    public override void Exit()
    {
    }
}
