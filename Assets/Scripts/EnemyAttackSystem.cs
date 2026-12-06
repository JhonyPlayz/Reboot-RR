using UnityEngine;

public class EnemyAttackSystem : MonoBehaviour
{
    [SerializeField] private GameObject bullet;
    [SerializeField] private Transform spine;
    [SerializeField] private Transform firePoint;
    [SerializeField] private Animator animator;
    [SerializeField] private float turnSpeed = 2.0f;
    [SerializeField] private float spineTiltSpeed = 6.0f;
    [SerializeField] private float maxPitchAngle = 40f;
    [SerializeField] private float verticalOffset = 1.5f;
    [SerializeField] private float shootRange = 10f;
    [SerializeField] private float fireRate = 1.0f;
    [SerializeField] private string inRangeParam = "InShootRange";
    [SerializeField] private string shootTriggerParam = "Shoot";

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
        RotateHorizontally();
        RotateSpineVertically();
    }

    private void FixedUpdate()
    {
        nextFireTime -= Time.fixedDeltaTime;
        bool inRange = IsPlayerInRange();

        if (animator != null)
        {
            animator.SetBool(inRangeParam, inRange);

            if (!inRange)
            {
                animator.ResetTrigger(shootTriggerParam);
            }
        }

        if (inRange && nextFireTime <= 0f)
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

    private void RotateHorizontally()
    {
        Vector3 flatDirection = new Vector3(
            player.transform.position.x - transform.position.x,
            0f,
            player.transform.position.z - transform.position.z
        );

        Quaternion targetYaw = Quaternion.LookRotation(flatDirection, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetYaw, Time.deltaTime * turnSpeed);
    }

    private void RotateSpineVertically()
    {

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
        if (!IsPlayerInRange())
        {
            return;
        }

        if (animator != null)
        {
            animator.ResetTrigger(shootTriggerParam);
        }

        if (bullet != null && firePoint != null)
        {
            Instantiate(bullet, firePoint.position, firePoint.rotation);
        }
    }
}