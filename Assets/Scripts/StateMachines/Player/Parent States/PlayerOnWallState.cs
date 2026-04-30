using UnityEngine;

public class PlayerOnWallState : PlayerBaseState
{
    public PlayerOnWallState(PlayerStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        //If needed, place any common state entry logic here
    }

    public override void Tick(float deltaTime)
    {
        //Handle universal player logic
        base.Tick(deltaTime);

        //If needed, check common state transitions here
    }

    public override void FixedTick(float fixedDeltaTime)
    {
        //Handle universal player logic
        base.FixedTick(fixedDeltaTime);

        //If needed, handle common movement/physics here
    }

    public override void Exit()
    {
        //If needed, handle common state exit logic here
    }
}
