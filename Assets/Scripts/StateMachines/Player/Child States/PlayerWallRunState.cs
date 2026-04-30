using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerWallRunState : PlayerBaseState
{
    private float _wallRunTimer;

    public PlayerWallRunState(PlayerStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        //Child state: Also activate the parent state
        _stateMachine.SwitchParentState(new PlayerOnWallState(_stateMachine));

        //Set the timer to determine when to exit this state
        _wallRunTimer = _player.MoveStats.WallRunTime;

        //Reset any lingering flags
        _player.ResetJumpValues();
        _player.ResetWallJumpValues();

        //Set relevant flags
        _player.IsWallRunning = true;

        //Prevent an immediate transition to Wall Jump when trying to wall run while ascending
        PlayerInputHandler.JumpWasPressed = false;

        //Check collisions every frame here for better responsiveness
        _player.CheckCollisionsEveryFrame = true;
    }

    public override void Tick(float deltaTime)
    {
        //Count the timer to determine when to exit this state
        _wallRunTimer -= deltaTime;

        //Check transition to wall jump state (after max run time reached)
        if(_wallRunTimer <= 0f)
        {
            _stateMachine.SwitchState(new PlayerWallJumpState(_stateMachine));
        }

        //Check transition to wall jump state (manual early exit)
        else if(PlayerInputHandler.JumpWasPressed)
        {
            _stateMachine.SwitchState(new PlayerWallJumpState(_stateMachine));
        }

        //Transition to mantle state (after reaching a ledge)
        else if(_player.ShouldMantleUp())
        {
            _stateMachine.SwitchState(new PlayerMantleUpState(_stateMachine));
        }

        //Transition after bumping head
        else if(_player.BumpedHead)
        {
            _stateMachine.SwitchState(new PlayerWallSlideState(_stateMachine));
        }
    }

    public override void FixedTick(float fixedDeltaTime)
    {
        //Accelerate upwards while wall running
        _player.ChangeVerticalVelocity(Mathf.Lerp(_player.VerticalVelocity, _player.MoveStats.WallRunSpeed, _player.MoveStats.WallRunAccelerationSpeed * fixedDeltaTime));        
    }

    public override void Exit()
    {
        //Set relevant flags
        _player.IsWallRunning = false;

        //Return back to checking collisions every physics update
        _player.CheckCollisionsEveryFrame = false;
    }
}
