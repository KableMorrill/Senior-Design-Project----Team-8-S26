using UnityEngine;

public class PlayerGroundedState : PlayerBaseState
{
    public PlayerGroundedState(PlayerStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {

    }

    public override void Tick(float deltaTime)
    {
        //Handle common logic
        base.Tick(deltaTime);

        //Check transition to jump state using jump input or coyote time
        if(PlayerInputHandler.JumpWasPressed)
        {
            if(_player.CanJump())
            {
                _stateMachine.SwitchState(new PlayerJumpState(_stateMachine));
            }
        }

        //Check transition to jump state using jump buffer (or coyote time)
        else if(_player.JumpBufferedOrCoyoteTimed())
        {
            _stateMachine.SwitchState(new PlayerJumpState(_stateMachine));
        }

        //Check transition to airborne state
        else if(_player.IsFalling)
        {
            _stateMachine.SwitchSoloState(new PlayerAirborneState(_stateMachine));
        }
    }

    public override void FixedTick(float fixedDeltaTime)
    {
        //Handle common logic
        base.FixedTick(fixedDeltaTime);
    }

    public override void Exit()
    {

    }
}
