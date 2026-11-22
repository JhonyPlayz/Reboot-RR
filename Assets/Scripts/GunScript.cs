using UnityEngine;
using UnityEngine.InputSystem;

public class GunScript : MonoBehaviour
{
    [SerializeField] private GameObject bullet;
    [SerializeField] private Transform shootPoint;

    public void Shoot(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        if (bullet == null || shootPoint == null) return;

        Instantiate(bullet, shootPoint.position, shootPoint.rotation);
    }
}