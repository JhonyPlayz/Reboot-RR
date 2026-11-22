using UnityEngine;

public class BulletScript : MonoBehaviour
{
    [Header("Bullet Propertis")]
    [SerializeField] private int damage = 10;
    [SerializeField] private float bulletSpeed = 25f;
    [SerializeField] private float lifeTime = 10f;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void FixedUpdate()
    {
        transform.Translate(Vector3.forward * (bulletSpeed * Time.fixedDeltaTime), Space.Self);
    }

    private void OnCollisionEnter(Collision collision)
    {
        HealthSystem healthSystem = collision.gameObject.GetComponentInParent<HealthSystem>();
        if (healthSystem != null)
        {
            Debug.Log("hit");
            healthSystem.TakeDamage(damage);
        }

        Destroy(gameObject);
    }

    public int GetDamage()
    {
        return damage;
    }
}