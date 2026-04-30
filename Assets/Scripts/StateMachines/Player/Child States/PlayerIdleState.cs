using UnityEngine;

public class PlayerIdleState : PlayerBaseState
{
    public PlayerIdleState(PlayerStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        //Child State: Also activate the parent state
        _stateMachine.SwitchParentState(new PlayerGroundedState(_stateMachine));
    }

    public override void Tick(float deltaTime)
    {
        //Check transition to walk state
        if(PlayerInputHandler.Movement != Vector2.zero)
        {
            _stateMachine.SwitchState(new PlayerWalkState(_stateMachine));
        }
    }

    public override void FixedTick(float fixedDeltaTime)
    {
        //The only movement covered here is deceleration
        _player.Move(_player.MoveStats.GroundAcceleration, _player.MoveStats.GroundDeceleration, PlayerInputHandler.Movement);
    }

    public override void Exit()
    {

    }
}
