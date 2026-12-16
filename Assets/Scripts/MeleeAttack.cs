using UnityEngine;
using UnityEngine.InputSystem;

public class MeleeAttack : MonoBehaviour
{
    [SerializeField] private GameObject swordPrefab;
    [SerializeField] private int damage = 25;
    [SerializeField] private float hitRadius = 1.5f;
    [SerializeField] private float hitDistance = 1.5f;
    [SerializeField] private float swingTime = 0.25f;
    [SerializeField] private AudioClip swingSound;
    private Vector3 sweep = new Vector3(1.3f, 0.5f, 1f);
    private Transform pivot;
    private float progress;
    private bool hasHit;
    private float side = 1f;

    public void Attack(InputAction.CallbackContext context)
    {
        if (!context.started) return;
        if (pivot != null) return;
        if(swingSound != null)
            AudioSource.PlayClipAtPoint(swingSound, transform.position);
        StartSwing();
    }

    void Update()
    {
        if (pivot == null) return;

        progress += Time.deltaTime / swingTime;
        Position();
        if (!hasHit && progress >= 0.5f)
        {
            Hit();
            hasHit = true;
        }

        if (progress >= 1f)
            Destroy(pivot.gameObject);
    }

    void Position()
    {
        Vector3 start = new Vector3(sweep.x * side, sweep.y, sweep.z);
        Vector3 end = new Vector3(-sweep.x * side, -sweep.y, sweep.z);
        pivot.localPosition = Vector3.Lerp(start, end, progress);
    }

    void StartSwing()
    {
        side = -side;
        progress = 0f;
        hasHit = false;

        pivot = new GameObject("SwordPivot").transform;
        pivot.SetParent(Camera.main.transform, false);
        pivot.localRotation = Quaternion.Euler(0f, 0f, 45f * side);
        Position();

        GameObject sword = Instantiate(swordPrefab, pivot);
        sword.transform.localPosition = Vector3.zero;
        sword.transform.localRotation = Quaternion.identity;
    }

    void Hit()
    {
        Transform cam = Camera.main.transform;
        Vector3 centre = cam.position + cam.forward * hitDistance;

        foreach (Collider col in Physics.OverlapSphere(centre, hitRadius))
        {
            HealthSystem health = col.GetComponentInParent<HealthSystem>();

            if (health != null && health.CompareTag("Enemy"))
            {
                health.TakeDamage(damage);
                return;
            }
        }
    }
}