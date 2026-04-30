using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    #region Event Data
        public event Action DamageEvent;
        public event Action DeathEvent;
    #endregion Event Data
    #region Health Data
        [SerializeField] int _maxHealth = 3;
        [SerializeField] int _currentHealth = 0;
    #endregion Health Data
    #region Audio Data
        [SerializeField] private AudioClip _damageSFX;
    #endregion Audio Data
    #region Invincibility Data
        [SerializeField] float _invincibilityDuration = 2.5f;
        private float _invincibilityTimer;
        public bool IsInvincible => _invincibilityTimer > 0f;
    #endregion Invincibility Data

    //Helper Method
    public bool IsDead() => _currentHealth <= 0;

    void Update()
    {
        if(_invincibilityTimer > 0f)
        {
            _invincibilityTimer -= Time.deltaTime;
        }
    }

    void Start()
    {
        HealthReset();

        //If this script is attached to the player, then update UI
        if(this.gameObject.tag == "Player")
        {
            UIUpdate();
        }
    }

    /// <summary>
    /// Update the player's health, and die if necessary.
    /// </summary>
    /// <param name="changeAmount">Negative for damage, positive for healing</param>
    public void HealthUpdate(int changeAmount)
    {
        //Only die once
        if(IsDead()) { return; }

        //If healing
        else if(changeAmount > 0)
        {
            //Update health, and don't go above the maximum
            _currentHealth = Mathf.Min(_currentHealth + changeAmount, _maxHealth);
        }

        //If damage
        else if(changeAmount < 0)
        {
            //Ignore damage during invincibility window
            if(IsInvincible) return;

            //Update health, and don't let it go below 0
            _currentHealth = Mathf.Max(_currentHealth + changeAmount, 0);

            //Start invincibility frames
            _invincibilityTimer = _invincibilityDuration;

            //Play damage sound
            if(SFXManager.Instance != null)
            {
                SFXManager.Instance.PlaySFX(_damageSFX);
            }

            //Trigger a damage event (if it exists)
            DamageEvent?.Invoke();

            //If now dead, trigger a death event (if it exists)
            if(IsDead())
            {
                DeathEvent?.Invoke();
            }
        }

        //If this script is attached to the player, then update UI
        if(gameObject.CompareTag("Player"))
        {
            UIUpdate();
        }
    }

    public void HealthReset()
    {
        //Set health to the maximum
        _currentHealth = _maxHealth;

        //If this script is attached to the player, then update UI
        if(gameObject.CompareTag("Player"))
        {
            UIUpdate();
        }
    }

    public void UIUpdate()
    {
        UIController.Instance.UpdateHealthUI(_currentHealth);
    }
}
