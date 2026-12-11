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

        if(currrentHealth <= 0 && gameObject.tag == "Enemy")
        {
            Destroy(gameObject);
            GameManager.instance.AddScore(100);
            GameManager.instance.AddMult(0.5f);
        }
        if(currrentHealth <= 0 && gameObject.tag == "Player")
        {
            GameManager.instance.GameOver();
        }
    }
}
