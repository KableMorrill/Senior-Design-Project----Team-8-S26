using UnityEngine;

public class PlayerWallJumpState : PlayerBaseState
{
    public PlayerWallJumpState(PlayerStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        //Also activate the parent state
        _stateMachine.SwitchParentState(new PlayerAirborneState(_stateMachine));

        _player.InitiateWallJump();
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
