using UnityEngine;

/// <summary>
/// This base class is used to ensure all player states have access to
/// the PlayerStateMachine (and subsequently PlayerController).
/// </summary>
public abstract class PlayerBaseState : HState
{
    protected PlayerStateMachine _stateMachine;
    protected PlayerController _player  => _stateMachine.PlayerController;

    public PlayerBaseState(PlayerStateMachine stateMachine)
    {
        _stateMachine = stateMachine;
    }

    //Player State Specific Functionality
    public override void Tick(float deltaTime)
    {
        //Debug.Log("Tick was called in PlayerBaseState");

        //If needed, add any universal player state transitions here
    }

    public override void FixedTick(float fixedDeltaTime)
    {
        //Debug.Log("FixedTick was called in PlayerBaseState");

        //If needed, add any universal player physics here
    }
}
