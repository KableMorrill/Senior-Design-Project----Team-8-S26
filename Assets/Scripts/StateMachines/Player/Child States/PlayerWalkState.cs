using UnityEngine;

public class PlayerWalkState : PlayerBaseState
{
    public PlayerWalkState(PlayerStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        //Also activate the parent state
        _stateMachine.SwitchParentState(new PlayerGroundedState(_stateMachine));
    }

    public override void Tick(float deltaTime)
    {
        //Check transition to idle state
        if(PlayerInputHandler.Movement == Vector2.zero)
        {
            _stateMachine.SwitchState(new PlayerIdleState(_stateMachine));
        }
    }

    public override void FixedTick(float fixedDeltaTime)
    {
        _player.Move(_player.MoveStats.GroundAcceleration, _player.MoveStats.GroundDeceleration, PlayerInputHandler.Movement);
    }

    public override void Exit()
    {

    }


}
