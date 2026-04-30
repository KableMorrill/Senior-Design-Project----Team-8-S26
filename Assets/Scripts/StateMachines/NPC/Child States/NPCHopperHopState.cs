using UnityEngine;

/// <summary>
/// The hopper NPC performs a burst of hops. Each hop launches the NPC into an arc.
/// After landing from each hop, it immediately starts the next one until the burst is complete.
/// Faces the player between hops if in detection range. Flips at edges when not chasing.
/// </summary>
public class NPCHopperHopState : NPCBaseState
{
    private int _hopsRemaining;
    private bool _wasAirborne;

    public NPCHopperHopState(NPCStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        _hopsRemaining = _npc.MoveStats.HopsPerBurst;
        _wasAirborne = false;

        //Perform the first hop immediately
        StartHop();
    }

    public override void Tick(float deltaTime)
    {
        if(_npc.IsDead)
        {
            _stateMachine.SwitchState(new NPCDeathState(_stateMachine));
            return;
        }

        //Track when the NPC leaves the ground
        if(!_npc.IsGrounded)
        {
            _wasAirborne = true;
        }

        //Detect landing
        if(_wasAirborne && _npc.IsGrounded)
        {
            _wasAirborne = false;
            _npc.Stop();

            if(_hopsRemaining > 0)
            {
                //Face the player between hops if in range
                if(_npc.IsPlayerInDetectionRange())
                {
                    _npc.FacePlayer();
                }
                //Flip at edges when patrolling
                else if(_npc.IsEdgeAhead())
                {
                    _npc.Flip();
                }

                StartHop();
            }
            else
            {
                //Burst complete, return to idle
                _stateMachine.SwitchState(new NPCHopperIdleState(_stateMachine));
            }
        }
    }

    public override void FixedTick(float fixedDeltaTime)
    {

    }

    public override void Exit()
    {
        _npc.Stop();
    }

    private void StartHop()
    {
        //Don't hop off edges unless chasing
        if(!_npc.IsPlayerInDetectionRange() && _npc.IsEdgeAhead())
        {
            _npc.Flip();
        }

        _npc.Hop();
        _hopsRemaining--;
    }
}
