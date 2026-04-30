using UnityEngine;

/// <summary>
/// Solo state that locks the player during dialogue.
/// Entered via SwitchSoloState, which exits both current parent and child states.
/// </summary>
public class PlayerDialogueState : PlayerBaseState
{
    public PlayerDialogueState(PlayerStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        //Stop the player in place
        _player.ChangeHorizontalVelocity(0f);
        _player.ChangeVerticalVelocity(0f);

        //Switch to the dialogue action map
        PlayerInputHandler.EnableDialogueInput();
    }

    public override void Tick(float deltaTime)
    {
        //Wait for the dialogue to end
        if(!DialogueManager.Instance.IsDialogueActive)
        {
            _stateMachine.SwitchState(new PlayerIdleState(_stateMachine));
        }
    }

    public override void FixedTick(float fixedDeltaTime)
    {
        //No physics while in dialogue
    }

    public override void Exit()
    {
        //Restore the player action map
        PlayerInputHandler.EnablePlayerInput();
    }
}
