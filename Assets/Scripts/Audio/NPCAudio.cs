using UnityEngine;

/// <summary>
/// Triggers NPC sound effects based on NPCController state.
/// Attach to the same GameObject as NPCController.
/// Assign clips in the Inspector — leave any slot empty to skip that sound.
/// Works for all NPC types (patrol, ranged, hopper).
/// All sounds are spatialized — they get quieter with distance.
/// </summary>
public class NPCAudio : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private AudioClip _footstepClip;
    [SerializeField] private float _footstepInterval = 0.35f;

    [Header("Combat")]
    [SerializeField] private AudioClip _shootClip;
    [SerializeField] private AudioClip _deathClip;

    [Header("Hopper")]
    [SerializeField] private AudioClip _hopClip;
    [SerializeField] private AudioClip _landClip;

    [Header("Detection")]
    [SerializeField] private AudioClip _alertClip;

    [Header("Volume")]
    [SerializeField] [Range(0f, 1f)] private float _volume = 0.7f;

    [Header("Spatial Audio")]
    [SerializeField] private float _minDistance = 3f;
    [SerializeField] private float _maxDistance = 20f;

    private NPCController _npc;
    private AudioSource _localSource;
    private bool _wasDead;
    private bool _wasGrounded;
    private bool _wasPlayerInRange;
    private float _footstepTimer;
    private float _lastShootTime;

    private void Awake()
    {
        _npc = GetComponent<NPCController>();

        //Create a local AudioSource for spatialized playback
        _localSource = gameObject.AddComponent<AudioSource>();
        _localSource.playOnAwake = false;
        _localSource.spatialBlend = 1f;
        _localSource.rolloffMode = AudioRolloffMode.Linear;
        _localSource.minDistance = _minDistance;
        _localSource.maxDistance = _maxDistance;
    }

    private void Start()
    {
        if(_npc != null)
        {
            _wasGrounded = _npc.IsGrounded;
        }
    }

    private void Update()
    {
        if(_npc == null) return;

        //Death: play once when the NPC dies
        if(!_wasDead && _npc.IsDead)
        {
            PlayLocal(_deathClip, _volume);
            _wasDead = true;
            return;
        }

        if(_npc.IsDead) return;

        //Alert: player just entered detection range
        bool playerInRange = _npc.IsPlayerInDetectionRange();
        if(!_wasPlayerInRange && playerInRange)
        {
            PlayLocal(_alertClip, _volume);
        }
        _wasPlayerInRange = playerInRange;

        //Hopper landing
        if(!_wasGrounded && _npc.IsGrounded)
        {
            PlayLocal(_landClip, _volume);
        }

        //Hopper takeoff (leaving ground)
        if(_wasGrounded && !_npc.IsGrounded)
        {
            PlayLocal(_hopClip, _volume);
        }

        _wasGrounded = _npc.IsGrounded;

        //Footsteps: grounded and moving (non-hopper NPCs)
        if(_npc.IsGrounded && Mathf.Abs(GetHorizontalSpeed()) > 0.1f)
        {
            _footstepTimer -= Time.deltaTime;
            if(_footstepTimer <= 0f)
            {
                PlayLocal(_footstepClip, _volume * 0.5f, Random.Range(0.9f, 1.1f));
                _footstepTimer = _footstepInterval;
            }
        }
        else
        {
            _footstepTimer = 0f;
        }
    }

    /// <summary>
    /// Call this from NPCController.FireProjectileAtPlayer() to play the shoot sound.
    /// </summary>
    public void PlayShootSound()
    {
        //Prevent double-plays in the same frame
        if(Time.time - _lastShootTime < 0.05f) return;
        _lastShootTime = Time.time;

        PlayLocal(_shootClip, _volume);
    }

    private void PlayLocal(AudioClip clip, float volume, float pitch = 1f)
    {
        if(clip == null || _localSource == null) return;

        _localSource.pitch = pitch;
        _localSource.PlayOneShot(clip, volume);
    }

    private float GetHorizontalSpeed()
    {
        Rigidbody2D rb = _npc.GetComponent<Rigidbody2D>();
        return rb != null ? Mathf.Abs(rb.linearVelocity.x) : 0f;
    }
}
