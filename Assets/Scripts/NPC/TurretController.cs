using UnityEngine;

/// <summary>
/// Handles turret-specific logic: player detection, projectile firing, and facing.
/// The turret is stationary and invulnerable — it ignores stomps and has no death state.
/// Attach alongside TurretStateMachine on the Turret GameObject.
/// </summary>
public class TurretController : MonoBehaviour
{
    [Header("Component Data")]
    public NPCMovementStats MoveStats;
    [SerializeField] private Collider2D _bodyCollider;

    #region Direction
        /// <summary> 1 = right, -1 = left </summary>
        public int FacingDirection { get; private set; } = 1;
    #endregion

    #region Player Reference
        public Transform PlayerTransform { get; private set; }
    #endregion

    private void Start()
    {
        FindPlayer();

        //Turrets don't move — freeze the Rigidbody2D entirely
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if(rb != null)
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
        }
    }

    private void Update()
    {
        //Retry finding the player if it wasn't available at Start
        if(PlayerTransform == null)
        {
            FindPlayer();
        }
    }

    private void FindPlayer()
    {
        PlayerController player = FindFirstObjectByType<PlayerController>();
        if(player != null)
        {
            PlayerTransform = player.transform;
        }
    }

    #region Detection

    /// <summary>
    /// Returns true if the player is within the turret's detection range.
    /// </summary>
    public bool IsPlayerInDetectionRange()
    {
        if(PlayerTransform == null) return false;
        return Vector2.Distance(transform.position, PlayerTransform.position) <= MoveStats.DetectionRange;
    }

    /// <summary>
    /// Returns true if the player has moved beyond the lose-aggro range.
    /// </summary>
    public bool HasPlayerEscaped()
    {
        if(PlayerTransform == null) return true;
        return Vector2.Distance(transform.position, PlayerTransform.position) > MoveStats.LoseAggroRange;
    }

    /// <summary>
    /// Returns the current distance to the player.
    /// </summary>
    public float DistanceToPlayer()
    {
        if(PlayerTransform == null) return float.MaxValue;
        return Vector2.Distance(transform.position, PlayerTransform.position);
    }

    #endregion Detection

    #region Facing

    /// <summary>
    /// Turn to face the player.
    /// </summary>
    public void FacePlayer()
    {
        if(PlayerTransform == null) return;

        float dirToPlayer = PlayerTransform.position.x - transform.position.x;
        if((dirToPlayer > 0f && FacingDirection < 0) || (dirToPlayer < 0f && FacingDirection > 0))
        {
            Flip();
        }
    }

    private void Flip()
    {
        FacingDirection *= -1;
        transform.Rotate(0f, 180f, 0f);
    }

    #endregion Facing

    #region Ranged Attack

    /// <summary>
    /// Returns true if there is no ground/wall between the turret and the player.
    /// </summary>
    public bool HasLineOfSightToPlayer()
    {
        if(PlayerTransform == null) return false;

        Vector2 origin = (Vector2)transform.position;
        Vector2 target = (Vector2)PlayerTransform.position;
        Vector2 direction = (target - origin).normalized;
        float distance = Vector2.Distance(origin, target);

        //Start the ray outside the turret's own collider so it doesn't hit itself
        float selfOffset = _bodyCollider != null ? _bodyCollider.bounds.extents.magnitude + 0.1f : 0.5f;
        Vector2 adjustedOrigin = origin + direction * selfOffset;
        float adjustedDistance = distance - selfOffset;

        if(adjustedDistance <= 0f) return true;

        RaycastHit2D hit = Physics2D.Raycast(adjustedOrigin, direction, adjustedDistance, MoveStats.GroundLayer);
        return hit.collider == null;
    }

    /// <summary>
    /// Fires a straight-line, gravity-free projectile toward the player.
    /// </summary>
    public void FireProjectileAtPlayer()
    {
        if(PlayerTransform == null || MoveStats.ProjectilePrefab == null) return;
        if(!HasLineOfSightToPlayer()) return;

        //Spawn the projectile ahead of the turret, outside its collider
        float spawnOffset = _bodyCollider != null ? _bodyCollider.bounds.extents.x + 0.3f : 1f;
        Vector2 startPos = (Vector2)transform.position + Vector2.right * (FacingDirection * spawnOffset);
        Vector2 targetPos = PlayerTransform.position;

        //Calculate direction toward player and apply fixed speed
        Vector2 direction = (targetPos - startPos).normalized;

        GameObject proj = Instantiate(MoveStats.ProjectilePrefab, startPos, Quaternion.identity);

        //Prevent the projectile from colliding with the turret that fired it
        Collider2D projCol = proj.GetComponent<Collider2D>();
        if(projCol != null && _bodyCollider != null)
        {
            Physics2D.IgnoreCollision(projCol, _bodyCollider);
        }

        //Disable gravity so the bullet travels in a straight line
        Rigidbody2D projRb = proj.GetComponent<Rigidbody2D>();
        projRb.gravityScale = 0f;
        projRb.linearVelocity = direction * MoveStats.TurretBulletSpeed;

        //Trigger shoot SFX if NPCAudio is attached
        NPCAudio npcAudio = GetComponent<NPCAudio>();
        if(npcAudio != null) npcAudio.PlayShootSound();
    }

    #endregion Ranged Attack
}
