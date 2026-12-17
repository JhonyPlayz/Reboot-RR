using UnityEngine;

public class EnemyHitbox : MonoBehaviour
{
    [SerializeField] private int damageMultiplier = 1;

    private HealthSystem health;

    private void Awake()
    {
        health = GetComponentInParent<HealthSystem>();
    }

    private void OnTriggerEnter(Collider other)
    {
        BulletScript bullet;
        if (other.TryGetComponent<BulletScript>(out bullet) && health != null)
        {
            health.TakeDamage(bullet.GetDamage() * damageMultiplier);
        }
    }
}