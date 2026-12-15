
using TMPro;
using UnityEngine;

public class GameTimer : MonoBehaviour
{
    [Header("Timer Settings")]
    [SerializeField, Min(0f)] private float startingTime = 60f;
    [SerializeField] TextMeshProUGUI timerText;

    // The player's remaining time.
    [SerializeField] private float timeRemaining;

   
    public CodeLevelInteractions codeInteractions;

    // Prevents the timer from repeatedly triggering death.
    private bool timerExpired = false;

    // Allows other scripts to read the remaining time.
    public float TimeRemaining => timeRemaining;

    private void Awake()
    {
        

        // Initialize the timer when the game starts.
        timeRemaining = Mathf.Max(0f, startingTime);
    }

    private void Update()
    {
        

        // Decrease the remaining time.
        timeRemaining -= Time.deltaTime;

        // Check whether the timer has expired.
        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            timerExpired = true;

            // Kill the player through their existing respawn system.
            codeInteractions.PlayerDeath("Shock");
        }

        int minutes = Mathf.FloorToInt(timeRemaining / 60);
        int seconds = Mathf.FloorToInt(timeRemaining % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    public void ResetTimer()
    {
        // Restore the original starting time.
        timeRemaining = Mathf.Max(0f, startingTime);

        // Allow the timer to expire again.
        timerExpired = false;
    }
}
