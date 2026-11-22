using UnityEngine;

public class HealthSystem : MonoBehaviour
{
    [SerializeField] private int maxHealth;
    private int currrentHealth;

    void Start()
    {
        currrentHealth = maxHealth;
    }
    void Update()
    {
        
    }

    public void TakeDamage(int damage)
    {
        currrentHealth -= damage;

        if(currrentHealth <= 0)
        {
            Destroy(gameObject);
        }
    }
}
