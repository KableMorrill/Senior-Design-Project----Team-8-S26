using UnityEngine;

/// <summary>
/// Death state for the ranged NPC. Same squish behavior as NPCDeathState.
/// </summary>
public class NPCRangedDeathState : NPCRangedBaseState
{
    private float _lingerTimer;
    private float _totalLingerTime;
    private Transform _npcTransform;
    private Vector3 _originalScale;

    public NPCRangedDeathState(RangedNPCStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        _npc.Stop();
        _lingerTimer = _npc.MoveStats.DeathLingerTime;
        _totalLingerTime = _lingerTimer;
        _npcTransform = _npc.transform;
        _originalScale = _npcTransform.localScale;
    }

    public override void Tick(float deltaTime)
    {
        _lingerTimer -= deltaTime;

        float progress = 1f - Mathf.Clamp01(_lingerTimer / _totalLingerTime);
        float yScale = Mathf.Lerp(_originalScale.y, 0f, progress);
        _npcTransform.localScale = new Vector3(_originalScale.x, yScale, _originalScale.z);

        if(_lingerTimer <= 0f)
        {
            _npc.DestroySelf();
        }
    }

    public override void FixedTick(float fixedDeltaTime)
    {

    }

    public override void Exit()
    {

    }
}
