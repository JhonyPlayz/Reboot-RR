using UnityEngine;

public class BulletScript : MonoBehaviour
{
    [Header("Bullet Propertis")]
    [SerializeField] private int damage = 10;
    [SerializeField] private float bulletSpeed = 25f;
    [SerializeField] private float lifeTime = 10f;
    [SerializeField] private AudioClip hitSound;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void FixedUpdate()
    {
        // Move the bullet forward based on its speed 
        transform.Translate(Vector3.forward * (bulletSpeed * Time.fixedDeltaTime), Space.Self);
    }

    private void OnCollisionEnter(Collision collision)
    {
        HealthSystem healthSystem = collision.gameObject.GetComponentInParent<HealthSystem>();
        if (healthSystem != null)
        {
            Debug.Log("hit");
            healthSystem.TakeDamage(damage);
            if(hitSound != null)
                AudioSource.PlayClipAtPoint(hitSound, transform.position);
        }

        Destroy(gameObject);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<EnemyHitbox>() == null) return;

        if (hitSound != null)
            AudioSource.PlayClipAtPoint(hitSound, transform.position);
        
        Destroy(gameObject);
    }
    public int GetDamage()
    {
        return damage;
    }
}