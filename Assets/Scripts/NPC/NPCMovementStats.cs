using UnityEngine;

[CreateAssetMenu(menuName = "NPC Movement")]
public class NPCMovementStats : ScriptableObject
{
    [Header("Patrol")]
    [Range(1f, 20f)] public float PatrolSpeed = 3f;

    [Header("Chase")]
    [Range(1f, 30f)] public float ChaseSpeed = 6f;
    [Range(1f, 30f)] public float DetectionRange = 8f;
    [Range(1f, 40f)] public float LoseAggroRange = 14f;

    [Header("Detection Rays")]
    public LayerMask GroundLayer;
    [Range(0.5f, 5f)] public float EdgeDetectionRayLength = 1.5f;
    [Range(0.1f, 2f)] public float WallDetectionRayLength = 0.3f;

    [Header("Ranged Attack")]
    public GameObject ProjectilePrefab;
    [Range(0.5f, 15f)] public float FireCooldown = 2f;
    [Range(0.2f, 3f)] public float ProjectileFlightTime = 0.8f;
    [Range(0.1f, 1f)] public float AttackRangeRatio = 0.75f;

    [Header("Turret")]
    [Range(1f, 30f)] public float TurretBulletSpeed = 8f;

    [Header("Hopper")]
    [Range(1, 10)] public int HopsPerBurst = 3;
    [Range(0.5f, 5f)] public float HopPauseTime = 2f;
    public float HopHeight = 6.5f;
    [Range(0.1f, 1f)] public float HopTimeTillApex = 0.35f;
    [Range(1f, 20f)] public float HopHorizontalSpeed = 5f;

    [Header("Stomp")]
    [Range(1f, 30f)] public float StompBounceForce = 15f;

    [Header("Death")]
    [Range(0f, 2f)] public float DeathLingerTime = 0.4f;

    [Header("Debug")]
    public bool ShowEdgeDetection = false;
    public bool ShowWallDetection = false;
    public bool ShowDetectionRange = false;
}
