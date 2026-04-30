/// <summary>
/// Parent State Responsibilities:
/// - Call the base implementation of both Tick and FixedTick
/// 
/// Child State Responsibilities:
/// - Change the current parent state to their parent
/// </summary>
public abstract class HState
{
    //NOTE: HState now functions like a normal state, with all HFSM logic handled in HStateMachine
    //public HState parentState;

    public HState(/*HState parentState = null*/)
    {
        //this.parentState = parentState;
    }

    public abstract void Enter();
    public abstract void Tick(float deltaTime);
    public abstract void FixedTick(float fixedDeltaTime);
    public abstract void Exit();
}