using UnityEngine;

/// <summary>
/// The hopper NPC sits still and waits between hop bursts.
/// Faces the player if in detection range before the next burst.
/// </summary>
public class NPCHopperIdleState : NPCBaseState
{
    private float _pauseTimer;

    public NPCHopperIdleState(NPCStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        _npc.Stop();
        _pauseTimer = _npc.MoveStats.HopPauseTime;
    }

    public override void Tick(float deltaTime)
    {
        if(_npc.IsDead)
        {
            _stateMachine.SwitchState(new NPCDeathState(_stateMachine));
            return;
        }

        _pauseTimer -= deltaTime;

        if(_pauseTimer <= 0f)
        {
            //Face the player if in range, otherwise keep current direction
            if(_npc.IsPlayerInDetectionRange())
            {
                _npc.FacePlayer();
            }

            _stateMachine.SwitchState(new NPCHopperHopState(_stateMachine));
        }
    }

    public override void FixedTick(float fixedDeltaTime)
    {

    }

    public override void Exit()
    {

    }
}
