using UnityEngine;

/// <summary>
/// Handles NPC physics, detection, and stomp logic.
/// Attach alongside NPCStateMachine on the NPC GameObject.
/// </summary>
public class NPCController : MonoBehaviour
{
    [Header("Component Data")]
    public NPCMovementStats MoveStats;
    [SerializeField] private Collider2D _bodyCollider;
    private Rigidbody2D _rb;

    #region State Flags
        public bool IsDead { get; private set; }
        /// <summary> True when the NPC is physically pressing against something to its front (wall, NPC, etc.) </summary>
        public bool IsBlockedAhead { get; private set; }
        /// <summary> True when the NPC's feet are touching the ground layer. </summary>
        public bool IsGrounded { get; private set; }
    #endregion

    #region Direction
        /// <summary> 1 = right, -1 = left </summary>
        public int FacingDirection { get; private set; } = 1;
    #endregion

    #region Player Reference
        public Transform PlayerTransform { get; private set; }
        private PlayerController _playerController;
    #endregion

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        //Reset each physics frame; OnCollisionStay2D will re-set it if still blocked
        IsBlockedAhead = false;

        CheckForGrounded();
    }

    private void CheckForGrounded()
    {
        Vector2 origin = new Vector2(_bodyCollider.bounds.center.x, _bodyCollider.bounds.min.y);
        Vector2 size = new Vector2(_bodyCollider.bounds.size.x * 0.9f, 0.02f);

        RaycastHit2D hit = Physics2D.BoxCast(origin, size, 0f, Vector2.down, 0.02f, MoveStats.GroundLayer);
        IsGrounded = hit.collider != null;
    }

    private void Start()
    {
        //Cache a reference to the player
        PlayerController player = FindFirstObjectByType<PlayerController>();
        if(player != null)
        {
            PlayerTransform = player.transform;
            _playerController = player;
        }
    }


    #region Movement

    /// <summary>
    /// Move horizontally at the given speed in the current facing direction.
    /// </summary>
    public void Move(float speed)
    {
        _rb.linearVelocity = new Vector2(speed * FacingDirection, _rb.linearVelocity.y);
    }

    /// <summary>
    /// Stop horizontal movement while preserving vertical velocity.
    /// </summary>
    public void Stop()
    {
        _rb.linearVelocity = new Vector2(0f, _rb.linearVelocity.y);
    }

    /// <summary>
    /// Reverse the NPC's facing direction.
    /// </summary>
    public void Flip()
    {
        FacingDirection *= -1;
        transform.Rotate(0f, 180f, 0f);
    }

    /// <summary>
    /// Turn to face the player if not already facing them.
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

    /// <summary>
    /// Launch the NPC into a hop arc. Uses custom gravity calculation based on HopHeight
    /// and HopTimeTillApex to control arc speed independently of height.
    /// </summary>
    public void Hop()
    {
        float adjustedHeight = MoveStats.HopHeight * 1.054f;
        float customGravity = -(2f * adjustedHeight) / Mathf.Pow(MoveStats.HopTimeTillApex, 2f);
        float initialVelocity = Mathf.Abs(customGravity) * MoveStats.HopTimeTillApex;

        //Scale the Rigidbody2D gravity to match the custom arc speed
        _rb.gravityScale = Mathf.Abs(customGravity / Physics2D.gravity.y);

        _rb.linearVelocity = new Vector2(MoveStats.HopHorizontalSpeed * FacingDirection, initialVelocity);
    }

    #endregion Movement


    #region Detection

    /// <summary>
    /// Returns true if the player is within the detection range.
    /// </summary>
    public bool IsPlayerInDetectionRange()
    {
        if(PlayerTransform == null) return false;
        return Vector2.Distance(transform.position, PlayerTransform.position) <= MoveStats.DetectionRange;
    }

    /// <summary>
    /// Returns true if the player is beyond the lose-aggro range.
    /// </summary>
    public bool HasPlayerEscaped()
    {
        if(PlayerTransform == null) return true;
        return Vector2.Distance(transform.position, PlayerTransform.position) > MoveStats.LoseAggroRange;
    }

    /// <summary>
    /// Raycasts downward from just ahead of the NPC's feet.
    /// Returns true if there is no ground ahead (edge detected).
    /// </summary>
    public bool IsEdgeAhead()
    {
        Vector2 origin = new Vector2(
            _bodyCollider.bounds.center.x + (FacingDirection * _bodyCollider.bounds.extents.x),
            _bodyCollider.bounds.min.y
        );

        RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.down, MoveStats.EdgeDetectionRayLength, MoveStats.GroundLayer);

        if(MoveStats.ShowEdgeDetection)
        {
            Debug.DrawRay(origin, Vector2.down * MoveStats.EdgeDetectionRayLength, hit.collider != null ? Color.green : Color.red);
        }

        return hit.collider == null;
    }

    /// <summary>
    /// Raycasts horizontally in the facing direction.
    /// Returns true if a wall is directly ahead.
    /// </summary>
    public bool IsWallAhead()
    {
        Vector2 origin = _bodyCollider.bounds.center;

        RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.right * FacingDirection, MoveStats.WallDetectionRayLength, MoveStats.GroundLayer);

        if(MoveStats.ShowWallDetection)
        {
            Debug.DrawRay(origin, Vector2.right * FacingDirection * MoveStats.WallDetectionRayLength, hit.collider != null ? Color.green : Color.red);
        }

        return hit.collider != null;
    }

    /// <summary>
    /// Returns the current distance to the player, or float.MaxValue if no player exists.
    /// </summary>
    public float DistanceToPlayer()
    {
        if(PlayerTransform == null) return float.MaxValue;
        return Vector2.Distance(transform.position, PlayerTransform.position);
    }

    /// <summary>
    /// Returns true if the player is within the inner half of the detection range.
    /// </summary>
    public bool IsPlayerInAttackRange()
    {
        return DistanceToPlayer() <= MoveStats.DetectionRange * MoveStats.AttackRangeRatio;
    }

    #endregion Detection


    #region Ranged Attack

    /// <summary> Time remaining before the NPC can fire again. Persists across state transitions. </summary>
    public float FireCooldownTimer { get; set; }

    /// <summary>
    /// Returns true if there is no ground/wall between the NPC and the player.
    /// </summary>
    public bool HasLineOfSightToPlayer()
    {
        if(PlayerTransform == null) return false;

        //Use the collider center as the origin so the ray doesn't start inside the ground
        Vector2 origin = _bodyCollider != null ? (Vector2)_bodyCollider.bounds.center : (Vector2)transform.position;
        Vector2 target = (Vector2)PlayerTransform.position;
        Vector2 direction = (target - origin).normalized;
        float distance = Vector2.Distance(origin, target);

        //Start the ray slightly outside the NPC's own collider
        float selfOffset = _bodyCollider != null ? _bodyCollider.bounds.extents.magnitude + 0.05f : 0.5f;
        Vector2 adjustedOrigin = origin + direction * selfOffset;
        float adjustedDistance = distance - selfOffset;

        if(adjustedDistance <= 0f) return true;

        RaycastHit2D hit = Physics2D.Raycast(adjustedOrigin, direction, adjustedDistance, MoveStats.GroundLayer);
        return hit.collider == null;
    }

    /// <summary>
    /// Spawns a projectile and launches it in an arc toward the player's current position.
    /// </summary>
    public void FireProjectileAtPlayer()
    {
        if(PlayerTransform == null || MoveStats.ProjectilePrefab == null) return;
        if(!HasLineOfSightToPlayer()) return;

        Vector2 startPos = (Vector2)transform.position + Vector2.up * 0.3f;
        Vector2 targetPos = PlayerTransform.position;

        float T = MoveStats.ProjectileFlightTime;
        float dx = targetPos.x - startPos.x;
        float dy = targetPos.y - startPos.y;
        float gravity = Physics2D.gravity.y;

        float vx = dx / T;
        float vy = (dy / T) - (0.5f * gravity * T);

        GameObject proj = Instantiate(MoveStats.ProjectilePrefab, startPos, Quaternion.identity);
        Rigidbody2D projRb = proj.GetComponent<Rigidbody2D>();
        projRb.linearVelocity = new Vector2(vx, vy);

        //Trigger shoot SFX if NPCAudio is attached
        NPCAudio npcAudio = GetComponent<NPCAudio>();
        if(npcAudio != null) npcAudio.PlayShootSound();
    }

    #endregion Ranged Attack


    #region Collision / Stomp / Death

    /// <summary>
    /// Checks a collision's contact normals to determine if something is blocking
    /// the NPC horizontally (from the side it is currently facing).
    /// </summary>
    private bool IsHorizontalBlockFromCollision(Collision2D collision)
    {
        foreach(ContactPoint2D contact in collision.contacts)
        {
            //contact.normal points from the other collider toward this NPC.
            //A horizontal block from the right means normal.x < 0 (pushing NPC left), etc.
            //We check if the normal opposes our facing direction and is mostly horizontal.
            float dot = contact.normal.x * FacingDirection;
            if(dot < -0.5f)
            {
                return true;
            }
        }
        return false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(IsDead) return;

        //Stomp check (player only)
        PlayerController player = collision.gameObject.GetComponent<PlayerController>();
        if(player == null)
        {
            player = collision.gameObject.GetComponentInParent<PlayerController>();
        }
        if(player == null) return;

        float playerBottom = collision.collider.bounds.min.y;
        float npcMidpoint = _bodyCollider.bounds.center.y;

        if(playerBottom >= npcMidpoint)
        {
            //Player stomped the NPC — kill the NPC, bounce the player
            Die();
            player.ChangeVerticalVelocity(MoveStats.StompBounceForce);
        }
        else
        {
            //Player touched the NPC from the side or below — take damage
            Health playerHealth = player.GetComponent<Health>();
            if(playerHealth != null)
            {
                playerHealth.HealthUpdate(-1);
            }
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if(IsDead) return;

        //Re-evaluate each physics frame (flag was reset in FixedUpdate)
        if(IsHorizontalBlockFromCollision(collision))
        {
            IsBlockedAhead = true;
        }
    }

    public void Die()
    {
        IsDead = true;
        Stop();
    }

    /// <summary>
    /// Call from NPCDeathState after the linger timer expires.
    /// </summary>
    public void DestroySelf()
    {
        Destroy(gameObject);
    }

    #endregion Collision / Stomp / Death


    #region Debug Gizmos

    private void OnDrawGizmosSelected()
    {
        if(MoveStats == null) return;

        if(MoveStats.ShowDetectionRange)
        {
            Gizmos.color = new Color(1f, 0f, 0f, 0.25f);
            Gizmos.DrawWireSphere(transform.position, MoveStats.DetectionRange);

            Gizmos.color = new Color(1f, 1f, 0f, 0.15f);
            Gizmos.DrawWireSphere(transform.position, MoveStats.LoseAggroRange);
        }
    }

    #endregion Debug Gizmos
}
