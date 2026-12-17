using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Time Settings")]
    [SerializeField] private float slowTimeScale = 0.2f;
    [SerializeField] private float maxTimeSlowDuration = 5;
    private float slowDuration;
    [SerializeField] private float rechargeSpeed = 0.5f;
    [SerializeField] private float minDurationToActivate = 2;
    [SerializeField] private Image timeSlowUI;
    private float baseFixedDeltaTime;
    private bool isSlowed = false;
    private bool activeSlowByGame;

    [Header("Score Settings")]
    private int score = 0;
    private int totalScore = 0;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text totalScoreText;
    [SerializeField] private Image decayBar;
    [SerializeField] private float scoreDecayRate = 5;

    [Header("Game Over Settings")]
    [SerializeField] private GameObject gameOverUI;
    [SerializeField] private TMP_Text gameOverScoreText;
    [SerializeField] private TMP_Text rebootCountdownText;
    private bool gameOver = false;
    private float rebootCountdownTime = 10f;
    private float scoreDecayTimer = 1f;
    private float scoreMultiplier = 1f;
    public static GameManager instance;
    void Awake()
    {
        instance = this;
        baseFixedDeltaTime = Time.fixedDeltaTime;
        slowDuration = maxTimeSlowDuration;
    }
    private void Update()
    {
        if (gameOver)
        {
            // Countdown to reboot the game after game over
            rebootCountdownTime -= Time.unscaledDeltaTime;
            if (rebootCountdownText != null)
            {
                rebootCountdownText.text = rebootCountdownTime.ToString("0.00");
            }
            if(rebootCountdownTime <= 0f)
            {
                Time.timeScale = 1f;
                Time.fixedDeltaTime = baseFixedDeltaTime * 1f;
                UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
            }
        }
        // Update the time slow UI and manage the slow duration
        timeSlowUI.fillAmount = slowDuration / maxTimeSlowDuration;
        if(isSlowed == true)
        {
            slowDuration -= Time.unscaledDeltaTime;
        }
        else
        {
            slowDuration += Time.unscaledDeltaTime * rechargeSpeed;
        }
        slowDuration = Mathf.Clamp(slowDuration, 0f, maxTimeSlowDuration);
        if(slowDuration <= 0f)
        {
            isSlowed = false;
            Time.timeScale = 1f;
            Time.fixedDeltaTime = baseFixedDeltaTime * 1f;
        }
        if(scoreMultiplier > 1f)
        {
            // Update the score decay bar and manage the score decay timer
            decayBar.fillAmount = 1f - (scoreDecayTimer / scoreDecayRate);
            scoreDecayTimer += Time.unscaledDeltaTime;
            if (scoreDecayTimer >= scoreDecayRate)
            {
                totalScore += Mathf.RoundToInt(score * scoreMultiplier);
                scoreMultiplier = 1f;
                score = 0;
                scoreDecayTimer = 0f;
                decayBar.fillAmount = 0f;
                UpdateScoreUI();
            }
        }
    }

    public void ActivateAbility(InputAction.CallbackContext context)
    {
        // Activate the time slow ability if the input action is performed
        if (!context.started) return;
        TimeSlow();
        
    }

    void TimeSlow()
    {
        // Toggle the time slow effect based on the current state and conditions
        if (isSlowed || slowDuration > minDurationToActivate || activeSlowByGame == true)
        {
            isSlowed = !isSlowed;
            float targetScale = isSlowed ? slowTimeScale : 1f;
            Time.timeScale = Mathf.Lerp(Time.timeScale, targetScale, 1f);
            Time.fixedDeltaTime = baseFixedDeltaTime * Mathf.Lerp(Time.timeScale, targetScale, 1f);
        }
    }

    public void AddScore(int amount)
    {
        score += Mathf.RoundToInt(amount * scoreMultiplier);
        ResetDecay();
        UpdateScoreUI();
    }
    public void AddMult(float amount)
    {
        scoreMultiplier += amount;
        ResetDecay();
        UpdateScoreUI();
    }
    private void UpdateScoreUI()
    {
        if(score == 0)
        {
            scoreText.text = "";
        }
        else
        {
            scoreText.text = score.ToString() + " x " + scoreMultiplier.ToString();
        }
        totalScoreText.text = totalScore.ToString();
    }
    private void ResetDecay()
    {
        scoreDecayTimer = 0f;
        decayBar.fillAmount = 1f;
    }
    
    public void GameOver()
    {
        // Handle the game over state, display the game over UI, and stop time
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        gameOver = true;
        Time.timeScale = 0f;
        Time.fixedDeltaTime = 0f;
        totalScore += Mathf.RoundToInt(score * scoreMultiplier);
        if (gameOverUI != null)
        {
            gameOverUI.SetActive(true);
            gameOverScoreText.text = "Final Score: " + totalScore.ToString();
        }
    }


}