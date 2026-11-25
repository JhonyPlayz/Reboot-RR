using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class EnemyAttackSystem : MonoBehaviour
{
    private GameObject player;
    [SerializeField] private GameObject bullet;
    [SerializeField] private GameObject spine;


    void Start()
    {
        player = GameObject.FindWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {

        Vector3 targetPosition = new Vector3(player.transform.position.x, transform.position.y, player.transform.position.z) - transform.position;
        Quaternion targetRotation = Quaternion.LookRotation(targetPosition, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 2.0f);

        /*
        Mathf.Clamp(targetPos.x, 40f, -40f);
        Vector3 xRotation = new Vector3(targetPos.x, spine.transform.position.y, spine.transform.position.z);
        spine.transform.rotation = Quaternion.LookRotation(xRotation);
        */

    }
}
