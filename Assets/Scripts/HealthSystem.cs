using UnityEngine;
using UnityEngine.UI;

public class HealthSystem : MonoBehaviour
{
    [SerializeField] private int maxHealth;
    [SerializeField] private Image healthBar;
    [SerializeField] private AudioClip deathSound;
    [SerializeField] private float minPitch = 0.9f;
    [SerializeField] private float maxPitch = 1.1f;

    private int currrentHealth;

    void Start()
    {
        currrentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        currrentHealth -= damage;
        if (healthBar != null)
        {
            healthBar.fillAmount = (float)currrentHealth / maxHealth;
        }

        if (currrentHealth <= 0 && gameObject.tag == "Enemy")
        {
            if (deathSound != null)
            {
                PlayDeathSound();
            }

            Destroy(gameObject);
            GameManager.instance.AddScore(100);
            GameManager.instance.AddMult(0.5f);
        }

        if (currrentHealth <= 0 && gameObject.tag == "Player")
        {
            GameManager.instance.GameOver();
        }
    }

    private void PlayDeathSound()
    {
        GameObject AudioObject = new GameObject("sound");
        AudioObject.transform.position = transform.position;

        AudioSource audioSource = AudioObject.AddComponent<AudioSource>();
        audioSource.clip = deathSound;

        float randomPitch = Random.Range(minPitch, maxPitch);
        audioSource.pitch = randomPitch;
        audioSource.spatialBlend = 1;
        audioSource.Play();

        Destroy(AudioObject, 1);
    }
}
