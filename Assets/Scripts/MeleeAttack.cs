using UnityEngine;
using UnityEngine.InputSystem;

public class MeleeAttack : MonoBehaviour
{
    [Header("Melee Attack Properties")]
    [SerializeField] private GameObject swordPrefab;
    [SerializeField] private int damage = 25;
    [SerializeField] private float hitRadius = 1.5f;
    [SerializeField] private float hitDistance = 1.5f;
    [SerializeField] private float swingTime = 0.25f;
    [Header("Audio")]
    [SerializeField] private AudioClip swingSound;
    private Vector3 sweep = new Vector3(1.3f, 0.5f, 1f);
    private Transform pivot;
    private float progress;
    private bool hasHit;
    private float side = 1f;

    public void Attack(InputAction.CallbackContext context)
    {
        // start the attack if the input action is performed, and no ongoing swing
        if (!context.started) return;
        if (pivot != null) return;
        if(swingSound != null)
            AudioSource.PlayClipAtPoint(swingSound, transform.position);
        StartSwing();
    }

    void Update()
    {
        if (pivot == null) return;
        // Update the swing progress and position
        progress += Time.deltaTime / swingTime;
        Position();
        if (!hasHit && progress >= 0.5f)
        {
            Hit();
            hasHit = true;
        }
        // Destroy the pivot after the swing is complete
        if (progress >= 1f)
            Destroy(pivot.gameObject);
    }

    void Position()
    {
        // set position of the pivot based on the swing progress and side
        Vector3 start = new Vector3(sweep.x * side, sweep.y, sweep.z);
        Vector3 end = new Vector3(-sweep.x * side, -sweep.y, sweep.z);
        pivot.localPosition = Vector3.Lerp(start, end, progress);
    }

    void StartSwing()
    {
        // Initialize the swing parameters and create the pivot and sword objects
        side = -side;
        progress = 0f;
        hasHit = false;

        pivot = new GameObject("SwordPivot").transform;
        pivot.SetParent(Camera.main.transform, false);
        pivot.localRotation = Quaternion.Euler(0f, 0f, 45f * side);
        Position();
        // Instantiate the sword prefab as a child of the pivot
        GameObject sword = Instantiate(swordPrefab, pivot);
        sword.transform.localPosition = Vector3.zero;
        sword.transform.localRotation = Quaternion.identity;
    }

    void Hit()
    {
        // Perform a hit detection using a sphere overlap at the calculated position in front of the camera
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