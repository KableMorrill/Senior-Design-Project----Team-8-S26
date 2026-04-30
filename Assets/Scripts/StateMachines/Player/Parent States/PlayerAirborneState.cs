using UnityEngine;

public class PlayerAirborneState : PlayerBaseState
{
    public PlayerAirborneState(PlayerStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {

    }

    public override void Tick(float deltaTime)
    {
        //Handle common logic
        base.Tick(deltaTime);

        //Check transition to jump/wall jump
        if(PlayerInputHandler.JumpWasPressed)
        {            
            //Handle Jump (through coyote time)
            if(_player.CanJump())
            {
                _stateMachine.SwitchState(new PlayerJumpState(_stateMachine));
            }

            //Handle Double Jump
            else if(_player.CanAirJump())
            {
                _stateMachine.SwitchState(new PlayerJumpState(_stateMachine));
            }

            //Handle Wall Jump (through "wall jump coyote time")
            else if(_player.CanWallJumpDueToPostBufferTimer() && !_player.ShouldWallRun())
            {
                _player.UseWallJumpMoveStats = true;
                _stateMachine.SwitchState(new PlayerWallJumpState(_stateMachine));
            }

            //Handle Wall Run (accounts for input)
            else if(_player.ShouldWallRun())
            {
                _stateMachine.SwitchState(new PlayerWallRunState(_stateMachine));
            }
        }

        else if(_player.JumpBufferedOrCoyoteTimed())
        {
            _stateMachine.SwitchState(new PlayerJumpState(_stateMachine));
        }

        //Check transition to idle
        else if(_player.HasLanded())
        {
            _stateMachine.SwitchState(new PlayerIdleState(_stateMachine));
        }

        //Check transition to wall slide
        else if(_player.ShouldWallSlide())
        {
            _stateMachine.SwitchState(new PlayerWallSlideState(_stateMachine));
        }
    }

    public override void FixedTick(float fixedDeltaTime)
    {
        //Handle common logic
        base.FixedTick(fixedDeltaTime);

        //Handle gravity
        _player.JumpPhysics();
        _player.WallJumpPhysics();

        //Handle midair movement
        if(_player.UseWallJumpMoveStats)
        {
            _player.Move(_player.MoveStats.WallJumpMoveAcceleration, _player.MoveStats.WallJumpMoveDeceleration, PlayerInputHandler.Movement);
        }
        else
        {
            _player.Move(_player.MoveStats.AirAcceleration, _player.MoveStats.AirDeceleration, PlayerInputHandler.Movement);
        }
    }

    public override void Exit()
    {

    }
}