using UnityEngine;

public class EnemyAttackSystem : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private GameObject bullet;
    [SerializeField] private Transform spine;
    [SerializeField] private Transform firePoint;
    [SerializeField] private Animator animator;

    [Header("Settings")]
    [SerializeField] private float turnSpeed = 2.0f;
    [SerializeField] private float spineTiltSpeed = 6.0f;
    [SerializeField] private float maxPitchAngle = 40f;
    [SerializeField] private float verticalOffset = 1f;
    [SerializeField] private float shootRange = 10f;
    [SerializeField] private float fireRate = 1.0f;
    [SerializeField] private string inRangeParam = "InShootRange";
    [SerializeField] private string shootTriggerParam = "Shoot";
    [SerializeField] private LayerMask WallMask;
    private GameObject player;
    private float nextFireTime;
    private float currentPitch;

    private void Start()
    {
        player = GameObject.FindWithTag("Player");
        nextFireTime = fireRate;
    }

    private void Update()
    {
        if (player == null) return;

        RotateHorizontally();
        RotateSpineVertically();
    }

    private void FixedUpdate()
    {
        if (player == null) return;

        nextFireTime -= Time.fixedDeltaTime;
        bool canShoot = IsPlayerInRange() && !WallInTheWay();

        if (animator != null)
        {
            animator.SetBool(inRangeParam, canShoot);

            if (!canShoot)
            {
                animator.ResetTrigger(shootTriggerParam);
            }
        }

        if (canShoot && nextFireTime <= 0f)
        {
            if (animator != null)
            {
                animator.ResetTrigger(shootTriggerParam);
                animator.SetTrigger(shootTriggerParam);
            }
            else
            {
                Fire();
            }

            nextFireTime = fireRate;
        }
    }

    private bool IsPlayerInRange()
    {
        return Vector3.Distance(transform.position, player.transform.position) <= shootRange;
    }

    private bool WallInTheWay()
    {
        // Perform a linecast from the fire point to check for walls in the way
        Vector3 start = firePoint != null ? firePoint.position : transform.position + Vector3.up * verticalOffset;
        Vector3 end = player.transform.position + Vector3.up * verticalOffset;

        return Physics.Linecast(start, end, WallMask);
    }

    private void RotateHorizontally()
    {
        Vector3 flatDirection = new Vector3(
            player.transform.position.x - transform.position.x,
            0f,
            player.transform.position.z - transform.position.z
        );

        if (flatDirection.sqrMagnitude < 0.0001f) return;

        Quaternion targetYaw = Quaternion.LookRotation(flatDirection, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetYaw, Time.deltaTime * turnSpeed);
    }

    private void RotateSpineVertically()
    {
        // Calculate the pitch angle needed to aim the spine towards the player
        Vector3 toPlayer = (player.transform.position + Vector3.up * verticalOffset) - spine.position;
        float horizontalDistance = new Vector2(toPlayer.x, toPlayer.z).magnitude;
        float pitch = Mathf.Atan2(toPlayer.y, horizontalDistance) * Mathf.Rad2Deg;

        pitch = -pitch;
        pitch = Mathf.Clamp(pitch, -maxPitchAngle, maxPitchAngle);
        currentPitch = Mathf.Lerp(currentPitch, pitch, Time.deltaTime * spineTiltSpeed);

        spine.localRotation = Quaternion.Euler(currentPitch, 0f, 0f);
    }

    public void Fire()
    {
        // Fire a bullet towards the player if the player is in range and there are no walls in the way
        if (player == null || !IsPlayerInRange() || WallInTheWay())
            return;
        animator.ResetTrigger(shootTriggerParam);

        if (bullet != null && firePoint != null)
        {
            Vector3 target = player.transform.position + Vector3.up * verticalOffset;
            Vector3 dir = (target - firePoint.position).normalized;
            Instantiate(bullet, firePoint.position, Quaternion.LookRotation(dir, Vector3.up));
        }
    }
}