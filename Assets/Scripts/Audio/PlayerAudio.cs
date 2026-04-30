using UnityEngine;

/// <summary>
/// Triggers player sound effects based on PlayerController state changes.
/// Attach to the same GameObject as PlayerController.
/// Assign clips in the Inspector — leave any slot empty to skip that sound.
/// </summary>
public class PlayerAudio : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private AudioClip _jumpClip;
    [SerializeField] private AudioClip _landClip;
    [SerializeField] private AudioClip _footstepClip;
    [SerializeField] private float _footstepInterval = 0.3f;

    [Header("Wall")]
    [SerializeField] private AudioClip _wallSlideClip;
    [SerializeField] private AudioClip _wallJumpClip;

    [Header("Volume")]
    [SerializeField] [Range(0f, 1f)] private float _volume = 0.7f;

    private PlayerController _player;
    private bool _wasGrounded;
    private bool _wasJumping;
    private bool _wasWallJumping;
    private float _footstepTimer;

    private void Awake()
    {
        _player = GetComponent<PlayerController>();
    }

    private void Update()
    {
        if(_player == null || SFXManager.Instance == null) return;

        bool grounded = IsGrounded();
        bool jumping = _player.IsJumping;
        bool wallJumping = _player.IsWallJumping;

        //Jump: was not jumping last frame, now jumping
        if(!_wasJumping && jumping)
        {
            SFXManager.Instance.PlaySFX(_jumpClip, _volume);
        }

        //Wall jump
        if(!_wasWallJumping && wallJumping)
        {
            SFXManager.Instance.PlaySFX(_wallJumpClip != null ? _wallJumpClip : _jumpClip, _volume);
        }

        //Landing: was airborne, now grounded and not jumping
        if(!_wasGrounded && grounded && !jumping && !wallJumping)
        {
            SFXManager.Instance.PlaySFX(_landClip, _volume);
        }

        //Footsteps: grounded and moving
        if(grounded && Mathf.Abs(_player.HorizontalVelocity) > 0.1f && !jumping)
        {
            _footstepTimer -= Time.deltaTime;
            if(_footstepTimer <= 0f)
            {
                SFXManager.Instance.PlaySFXRandomPitch(_footstepClip, _volume * 0.6f);
                _footstepTimer = _footstepInterval;
            }
        }
        else
        {
            _footstepTimer = 0f;
        }

        _wasGrounded = grounded;
        _wasJumping = jumping;
        _wasWallJumping = wallJumping;
    }

    private bool IsGrounded()
    {
        //Use the body collider to check for ground the same way PlayerController does
        Collider2D col = _player._bodyCollider;
        if(col == null) return false;

        Vector2 origin = new Vector2(col.bounds.center.x, col.bounds.min.y);
        RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.down, 0.05f, _player.MoveStats.GroundLayer);
        return hit.collider != null;
    }
}
