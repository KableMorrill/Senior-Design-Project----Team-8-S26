using UnityEngine;

/// <summary>
/// Flashes the player's sprite during invincibility frames by toggling visibility.
/// Attach to the same GameObject as Health and PlayerController.
/// </summary>
public class DamageFlash : MonoBehaviour
{
    [Header("Flash Settings")]
    [SerializeField] private float _flashInterval = 0.1f;

    private Health _health;
    private SpriteRenderer _spriteRenderer;
    private float _flashTimer;
    private bool _isHidden;

    private void Start()
    {
        _health = GetComponent<Health>();
        _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    private void LateUpdate()
    {
        if(_health == null || _spriteRenderer == null) return;

        if(_health.IsInvincible)
        {
            _flashTimer -= Time.deltaTime;
            if(_flashTimer <= 0f)
            {
                _isHidden = !_isHidden;
                _spriteRenderer.enabled = !_isHidden;
                _flashTimer = _flashInterval;
            }
        }
        else if(_isHidden)
        {
            _spriteRenderer.enabled = true;
            _isHidden = false;
        }
    }
}
