using UnityEngine;

/// <summary>
/// Attach to a projectile prefab. Destroys itself on contact or after a timeout.
/// The prefab needs: SpriteRenderer, Rigidbody2D (gravity scale 1), CircleCollider2D.
/// </summary>
public class NPCProjectile : MonoBehaviour
{
    [SerializeField] private float _lifetime = 5f;

    private void Start()
    {
        Destroy(gameObject, _lifetime);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        //Ignore collisions with NPCs so the projectile passes through enemies
        if(collision.gameObject.GetComponent<NPCController>() != null) return;
        if(collision.gameObject.GetComponent<TurretController>() != null) return;

        //Damage the player if hit
        PlayerController player = collision.gameObject.GetComponent<PlayerController>();
        if(player == null)
        {
            player = collision.gameObject.GetComponentInParent<PlayerController>();
        }
        if(player != null)
        {
            Health playerHealth = player.GetComponent<Health>();
            if(playerHealth != null)
            {
                playerHealth.HealthUpdate(-1);
            }
        }

        Destroy(gameObject);
    }
}
