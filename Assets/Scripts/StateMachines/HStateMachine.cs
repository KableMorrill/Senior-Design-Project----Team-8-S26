/// <summary>
/// The base Hierarchical (2-Tiered) Finite State Machine class. This class supports keeping
/// track of both parent and child states, as well as switching between them.
/// </summary>
using Unity.IO.LowLevel.Unsafe;
using UnityEngine;

public abstract class HStateMachine : MonoBehaviour
{
    #region Component Data
        protected HState currentState;
        protected HState currentParentState;
    #endregion

    /// <summary>
    /// Updates both the current parent state and current child state.
    /// </summary>
    public virtual void Update()
    {
        if(currentParentState != null)
        {
            currentParentState.Tick(Time.deltaTime);
        }
        if(currentState != null)
        {
            currentState.Tick(Time.deltaTime);
        }
    }

    private void FixedUpdate()
    {
        if(currentParentState != null)
        {
            currentParentState.FixedTick(Time.fixedDeltaTime);
        }
        if(currentState != null)
        {
            currentState.FixedTick(Time.fixedDeltaTime);
        }
    }

    /// <summary>
    /// Switches the current child state only.
    /// </summary>
    public void SwitchState(HState newState)
    {       
        currentState?.Exit();
        currentState = newState;
        currentState.Enter();
    }

    /// <summary>
    /// Switches the current parent state only.
    /// </summary>
    public void SwitchParentState(HState newParentState)
    {
        //Support switching between "sibling" child states (same parent)
        if(newParentState == currentParentState) { return; }

        currentParentState?.Exit();
        currentParentState = newParentState;
        currentParentState.Enter();
    }

    /// <summary>
    /// Switch to a "solo" state, exiting both current states and entering a single parent state.
    /// </summary>
    public void SwitchSoloState(HState newState)
    {
        //Exit both current states
        currentState?.Exit();
        currentState = null;
        currentParentState?.Exit();

        //Enter the new state
        currentParentState = newState;
        currentParentState.Enter();
    }
}