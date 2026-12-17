using UnityEngine;

public class GunScript : MonoBehaviour
{
    [Header("Gun Settings")]
    [SerializeField] private GameObject bullet;
    [SerializeField] private Transform shootPoint;
    [SerializeField] private GameObject outerCrosshair;
    [SerializeField] private GameObject innerCrosshair;
    [SerializeField] private float shootCooldown = 2.5f;
    [SerializeField] private float lockTime = 1.5f;
    [SerializeField] private float lockRange = 100f;

    private float cooldownTimer;
    private float lockProgress;
    private Vector3 innerStartScale;

    private void Start()
    {
        innerStartScale = innerCrosshair.transform.localScale;
        cooldownTimer = shootCooldown;
        ShowCrosshairs(false);
    }

    private void Update()
    {
        // Update the cooldown timer and lock-on progress for shooting
        if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime;
            if (cooldownTimer <= 0f) ShowCrosshairs(true);
            return;
        }

        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        bool onEnemy = Physics.Raycast(ray, out RaycastHit hit, lockRange) && hit.collider.CompareTag("Enemy");
        // Update the lock-on progress based on whether the raycast hit an enemy
        if (onEnemy == true)
        {
            lockProgress += Time.deltaTime / lockTime;
        }
        else
        {
            lockProgress -= Time.deltaTime / lockTime;
        }
        lockProgress = Mathf.Clamp(lockProgress, 0f, 1f);

        innerCrosshair.transform.localScale = innerStartScale * Mathf.Lerp(1f, 2f, lockProgress);
        // Fire the gun if the lock-on progress is complete
        if (lockProgress >= 1f)
        {
            Fire(hit.point);
        }
    }

    private void Fire(Vector3 target)
    {
        // Instantiate the bullet at the shoot point and set its direction towards the target
        Instantiate(bullet, shootPoint.position, Quaternion.LookRotation(target - shootPoint.position));

        cooldownTimer = shootCooldown;
        lockProgress = 0f;
        innerCrosshair.transform.localScale = innerStartScale;
        ShowCrosshairs(false);
    }

    private void ShowCrosshairs(bool show)
    {
        outerCrosshair.SetActive(show);
        innerCrosshair.SetActive(show);
    }
}