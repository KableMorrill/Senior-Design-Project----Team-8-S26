using UnityEngine;

public class PlayerMantleUpState : PlayerBaseState
{
    //Local Variables
    private bool _lowerMantlePointHasIntersected;
    private float _mantleUpTimer;

    public PlayerMantleUpState(PlayerStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        //Child state: Also activate the parent state
        _stateMachine.SwitchParentState(new PlayerMantleState(_stateMachine));

        //Set relevant flags
        _player.IsMantlingUp = true;
        _lowerMantlePointHasIntersected = false;

        //Start the mantle up timer
        _mantleUpTimer = _player.MoveStats.MaxMantleUpTime;

        //Clear any lingering jump/wall jump state from before the mantle
        _player.ResetJumpValues();
        _player.ResetWallJumpValues();

        //Reset velocities to prevent player from slipping off the bottom of the platform while mantling
        if(_player.VerticalVelocity < 0f)
        {
            _player.ChangeVerticalVelocity(0f);
        }
        _player.ChangeHorizontalVelocity(0f);

        //Prevent an immediate transition to Wall Jump
        PlayerInputHandler.JumpWasPressed = false;

        //Check collisions every frame here for better responsiveness
        _player.CheckCollisionsEveryFrame = true;
    }

    public override void Tick(float deltaTime)
    {
        //Tick the mantle up timer
        _mantleUpTimer -= deltaTime;

        //Check if the lower point has intersected any time during the current mantle up
        if(_player.LowerMantlePointIntersecting && !_lowerMantlePointHasIntersected)
        {
            _lowerMantlePointHasIntersected = true;
        }

        //Check transition to mantle over (the lower point intersected before but isn't intersecting now)
        if(_lowerMantlePointHasIntersected && !_player.LowerMantlePointIntersecting)
        {
            _stateMachine.SwitchState(new PlayerMantleOverState(_stateMachine));
        }

        //A last-resort fallback to start falling if this state is entered incorrectly (prevents infinite mantle glitch)
        if(_mantleUpTimer <= 0f)
        {
            _stateMachine.SwitchSoloState(new PlayerAirborneState(_stateMachine));
        }
    }

    public override void FixedTick(float fixedDeltaTime)
    {
        //Accelerate upwards while mantling upwards
        _player.ChangeVerticalVelocity(Mathf.Lerp(_player.VerticalVelocity, _player.MoveStats.MantleUpSpeed, _player.MoveStats.MantleAccelerationSpeed * fixedDeltaTime));
    }

    public override void Exit()
    {
        //Set relevant flags
        _player.IsMantlingUp = false;
        _lowerMantlePointHasIntersected = false;

        //Snap to the surface before mantling over
        _player.SnapToCorner();

        //Return back to checking collisions every physics update
        _player.CheckCollisionsEveryFrame = false;
    }
}
