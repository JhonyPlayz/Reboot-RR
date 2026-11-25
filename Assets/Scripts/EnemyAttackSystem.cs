using UnityEngine;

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
        Vector3 targetPos = player.transform.position - transform.position;
        Vector3 yRotation = new Vector3(transform.position.x, targetPos.y, transform.position.z);
        Debug.Log(yRotation);
        gameObject.transform.rotation = Quaternion.LookRotation(yRotation);
        Mathf.Clamp(targetPos.x, 40f, -40f);
        targetPos = new Vector3(targetPos.x, transform.position.y, transform.position.z);
        spine.transform.rotation = Quaternion.LookRotation(targetPos);
    }
}
