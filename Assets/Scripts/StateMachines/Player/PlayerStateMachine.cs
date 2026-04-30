using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Manages the player's states and gives all player states access to the PlayerController.
/// </summary>
public class PlayerStateMachine : HStateMachine
{
    public PlayerController PlayerController { get; private set; }
    
    private void Awake()
    {
        PlayerController = GetComponent<PlayerController>();
    }

    void Start()
    {
        //Switch to the starting state upon starting the game
        SwitchState(new PlayerIdleState(this));
    }

    public override void Update()
    {
        base.Update();

        //State tracking (Player Only)
        if(currentParentState != null)
        { DebugStats.Instance.CurrentParentState = currentParentState.GetType().Name; }
        else
        { DebugStats.Instance.CurrentParentState = "None"; }

        if(currentState != null)
        { DebugStats.Instance.CurrentChildState = currentState.GetType().Name; }
        else
        { DebugStats.Instance.CurrentChildState = "None"; }
    }

    /// <summary>
    /// A helper method to check the current parent state of the player without exposing the reference directly.
    /// </summary>
    public string GetCurrentParentState()
    {
        if(currentParentState != null)
        {
            return currentParentState.GetType().Name;
        }
        else
        {
            return "None";
        }
    }

    /// <summary>
    /// A helper method to check the current child state of the player without exposing the reference directly.
    /// </summary>
    public string GetCurrentState()
    {
        if(currentState != null)
        {
            return currentState.GetType().Name;
        }
        else
        {
            return "None";
        }
    }
}
