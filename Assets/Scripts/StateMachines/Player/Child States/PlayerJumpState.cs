using UnityEngine;

public class PlayerJumpState : PlayerBaseState
{
    public PlayerJumpState(PlayerStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        //Also activate the parent state
        _stateMachine.SwitchParentState(new PlayerAirborneState(_stateMachine));

        _player.InitiateJump();
    }

    public override void Tick(float deltaTime)
    {

    }

    public override void FixedTick(float fixedDeltaTime)
    {
        
    }

    public override void Exit()
    {

    }
}
