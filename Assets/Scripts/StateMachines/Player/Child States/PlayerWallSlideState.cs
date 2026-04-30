using UnityEngine;

public class PlayerWallSlideState : PlayerBaseState
{
    private Vector2 _hitPosition;
    public PlayerWallSlideState(PlayerStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        //Child state: Also activate the parent state
        _stateMachine.SwitchParentState(new PlayerOnWallState(_stateMachine));

        //Reset any lingering flags
        _player.ResetJumpValues();
        _player.ResetWallJumpValues();

        //Set relevant flags
        _player.IsWallSlideFalling = false;
        _player.IsWallSliding = true;

        //Reset the player's jump count if intended
        if(_player.MoveStats.ResetJumpsOnWallSlide)
        {
            _player.ReplenishJumps();
        }

        //Check collisions every frame here for better responsiveness
        _player.CheckCollisionsEveryFrame = true;
    }

    public override void Tick(float deltaTime)
    {
        //Check transition to airborne state (moving away from wall)
        if(_player.ShouldStopWallSliding())
        {
            _player.IsWallSlideFalling = true;
            _player.StopWallSliding();

            _stateMachine.SwitchSoloState(new PlayerAirborneState(_stateMachine));
        }

        //Check transition to idle state (landing on the ground at the bottom of a wall)
        else if(_player.HasLanded())
        {
            _stateMachine.SwitchState(new PlayerIdleState(_stateMachine));
        }

        //Check transition to wall jump state
        else if(PlayerInputHandler.JumpWasPressed && _player.CanWallJumpDueToPostBufferTimer() && !_player.ShouldWallRun())
        {
            _player.UseWallJumpMoveStats = true;
            _stateMachine.SwitchState(new PlayerWallJumpState(_stateMachine));
        }

        //Check transition to wall run state (accounts for input)
        else if(_player.ShouldWallRun())
        {
            _stateMachine.SwitchState(new PlayerWallRunState(_stateMachine));
        }
    }

    public override void FixedTick(float fixedDeltaTime)
    {
        _player.ChangeVerticalVelocity(Mathf.Lerp(_player.VerticalVelocity, -_player.MoveStats.WallSlideSpeed, _player.MoveStats.WallSlideDecelerationSpeed * Time.fixedDeltaTime));

        if(_player.UseWallJumpMoveStats)
        {
            _player.Move(_player.MoveStats.WallJumpMoveAcceleration, _player.MoveStats.WallJumpMoveDeceleration, PlayerInputHandler.Movement);
        }

        //Used for movement
        MoveCheck();
    }

    public override void Exit()
    {
        //Reset relevant flags
        _player.IsWallSliding = false;

        //Return back to checking collisions every physics update
        _player.CheckCollisionsEveryFrame = false;
    }

    /// <summary>
    /// Prevents the player from occasionally getting stuck at the right angle on certain floors
    /// </summary>
    private void MoveCheck()
    {
        if(_player.WallHit.collider != null)
        {
            _hitPosition = _player.WallHit.collider.ClosestPoint(_player.transform.position);

            //If the player is moving towards a wall, temporarily ignore their horizontal movement
            if(PlayerInputHandler.Movement.x > 0 && _hitPosition.x > _player.transform.position.x)
            {
                //_player.Move(_player.MoveStats.AirAcceleration, _player.MoveStats.AirDeceleration, Vector2.zero);
                _player.ChangeHorizontalVelocity(0);
            }
            else if(PlayerInputHandler.Movement.x < 0 && _hitPosition.x < _player.transform.position.x)
            {
                //_player.Move(_player.MoveStats.AirAcceleration, _player.MoveStats.AirDeceleration, Vector2.zero);
                _player.ChangeHorizontalVelocity(0);
            }
            else if(PlayerInputHandler.Movement.x == 0)
            {
                _player.ChangeHorizontalVelocity(0);
            }
            //If the player is moving away from a wall, move as usual
            else
            {
                _player.Move(_player.MoveStats.AirAcceleration, _player.MoveStats.AirDeceleration, PlayerInputHandler.Movement);
            }
        }
    }
}
