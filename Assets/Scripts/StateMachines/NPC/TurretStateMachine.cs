using UnityEngine;

/// <summary>
/// State machine for the turret NPC.
/// The turret has two states: idle (scanning) and attack (firing).
/// </summary>
public class TurretStateMachine : HStateMachine
{
    public TurretController TurretController { get; private set; }

    private void Awake()
    {
        TurretController = GetComponent<TurretController>();
    }

    void Start()
    {
        SwitchState(new TurretIdleState(this));
    }
}
