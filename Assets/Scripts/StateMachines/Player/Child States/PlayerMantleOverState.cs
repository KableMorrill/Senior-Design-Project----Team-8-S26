using UnityEngine;

public class PlayerMantleOverState : PlayerBaseState
{
    private float _mantleOverTimer;
    private bool _mantleRight;
    public PlayerMantleOverState(PlayerStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        //Child state: Also activate the parent state
        _stateMachine.SwitchParentState(new PlayerMantleState(_stateMachine));

        //Set relevant flags
        _player.IsMantlingOver = true;

        //Reset the player's velocity from mantling up
        _player.ChangeVerticalVelocity(0f);
        _player.ChangeHorizontalVelocity(0f);

        //Initialize the mantle timer
        _mantleOverTimer = _player.MoveStats.MantleOverTime;

        //Mantle in the same direction the player is facing
        if(_player.IsFacingRight)
        {
            _mantleRight = true;
        }
        else
        {
            _mantleRight = false;
        }
    }

    public override void Tick(float deltaTime)
    {
        //Count the timer to determine when to exit this state
        _mantleOverTimer -= deltaTime;

        //Check transition to Idle state (after max mantle time reached)
        if(_mantleOverTimer <= 0f)
        {
            _stateMachine.SwitchState(new PlayerIdleState(_stateMachine));
        }
    }

    public override void FixedTick(float fixedDeltaTime)
    {
        //Accelerate left or right, depending on the player's original direction
        if(_mantleRight)
        {
            _player.ChangeHorizontalVelocity(Mathf.Lerp(_player.HorizontalVelocity, _player.MoveStats.MantleOverSpeed, _player.MoveStats.MantleAccelerationSpeed * fixedDeltaTime)); 
        }
        else
        {
            _player.ChangeHorizontalVelocity(Mathf.Lerp(_player.HorizontalVelocity, -_player.MoveStats.MantleOverSpeed, _player.MoveStats.MantleAccelerationSpeed * fixedDeltaTime)); 
        }
    }

    public override void Exit()
    {
        //Set relevant flags
        _player.IsMantlingOver = false;

        //Cancel momentum after mantling
        _player.ChangeHorizontalVelocity(0f);
        _player.ChangeVerticalVelocity(0f);
    }
}
