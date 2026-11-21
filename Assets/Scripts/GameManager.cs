using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    [Header("Time Settings")]
    [SerializeField] private float slowTimeScale = 0.2f;
    [SerializeField] private float maxTimeSlowDuration = 5;
    private float slowDuration;
    [SerializeField] private float rechargeSpeed = 0.5f;
    [SerializeField] private float minDurationToActivate = 2;

    private float baseFixedDeltaTime;
    private bool isSlowed = false;
    private bool activeSlowByGame;

    void Awake()
    {
        baseFixedDeltaTime = Time.fixedDeltaTime;
        slowDuration = maxTimeSlowDuration;
    }
    private void Update()
    {
        
        if(isSlowed == true)
        {
            slowDuration -= Time.unscaledDeltaTime;
        }
        else
        {
            slowDuration += Time.unscaledDeltaTime * rechargeSpeed;
        }
        slowDuration = Mathf.Clamp(slowDuration, 0f, maxTimeSlowDuration);
        Debug.Log(slowDuration);
        if(slowDuration <= 0f)
        {
            isSlowed = false;
            Time.timeScale = 1f;
            Time.fixedDeltaTime = baseFixedDeltaTime * 1f;
        }
    }

    public void ActivateAbility(InputAction.CallbackContext context)
    {
        if (!context.started) return;
        TimeSlow();
        
    }

    void TimeSlow()
    {
        if (isSlowed || slowDuration > minDurationToActivate || activeSlowByGame == true)
        {
            isSlowed = !isSlowed;
            float targetScale = isSlowed ? slowTimeScale : 1f;
            Time.timeScale = Mathf.Lerp(Time.timeScale, targetScale, 1f);
            Time.fixedDeltaTime = baseFixedDeltaTime * Mathf.Lerp(Time.timeScale, targetScale, 1f);
        }
    }

}