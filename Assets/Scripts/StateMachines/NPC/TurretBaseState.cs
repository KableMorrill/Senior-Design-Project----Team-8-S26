/// <summary>
/// Base class for turret states. Provides access to
/// the TurretStateMachine and TurretController.
/// </summary>
public abstract class TurretBaseState : HState
{
    protected TurretStateMachine _stateMachine;
    protected TurretController _turret => _stateMachine.TurretController;

    public TurretBaseState(TurretStateMachine stateMachine)
    {
        _stateMachine = stateMachine;
    }
}
