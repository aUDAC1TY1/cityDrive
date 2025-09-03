using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public enum State { Idle, Running, Dead }
    public State CurrentState { get; private set; } = State.Idle;

    public float startSpeed = 8f;
    public float maxSpeed = 35f;
    public float accelPerSecond = 0.25f;

    public float CurrentSpeed { get; private set; } = 0f;
    public float distance; // optional if you still want to display distance

    public int score; // total score (time + bonuses)
    private float scoreTimer; // tracks 1 point per second

    public GameObject gameOverPanel;

    void Awake()
    {
        Instance = this;
        Application.targetFrameRate = 60;
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }

    void Update()
    {
        if (CurrentState != State.Running) return;

        CurrentSpeed = Mathf.Min(maxSpeed, CurrentSpeed + accelPerSecond * Time.deltaTime);
        distance += CurrentSpeed * Time.deltaTime;

        // Time-based score: +1 per second
        scoreTimer += Time.deltaTime;
        if (scoreTimer >= 1f)
        {
            score += 1;
            scoreTimer = 0f;
        }
    }

    public void StartRun()
    {
        if (CurrentState != State.Idle) return;
        CurrentState = State.Running;
        CurrentSpeed = startSpeed;
        distance = 0f;
        score = 0;
        scoreTimer = 0f;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        Debug.Log("Game Started!");
    }

    public void GameOver()
    {
        if (CurrentState != State.Running) return;

        CurrentState = State.Dead;
        CurrentSpeed = 0f;

        if (AudioManager.Instance != null && AudioManager.Instance.GOsound != null)
            AudioManager.Instance.backgroundsound.PlayOneShot(AudioManager.Instance.GOsound);

        StartCoroutine(GameOverSequence());
    }

    private IEnumerator GameOverSequence()
    {
        Rigidbody carRb = FindObjectOfType<PlayerController>()?.GetComponent<Rigidbody>();
        if (carRb != null)
        {
            carRb.isKinematic = false;
            carRb.AddForce(Vector3.up * 500f + Vector3.back * 200f);
        }

        yield return new WaitForSeconds(1f);

        int finalScore = score;
        int finalDistance = Mathf.FloorToInt(distance);

        int highScore = PlayerPrefs.GetInt("HighScore", 0);
        if (finalScore > highScore)
            PlayerPrefs.SetInt("HighScore", finalScore);

        int highDistance = PlayerPrefs.GetInt("HighDistance", 0);
        if (finalDistance > highDistance)
            PlayerPrefs.SetInt("HighDistance", finalDistance);

        int totalPoints = PlayerPrefs.GetInt("TotalPoints", 0);
        totalPoints += finalScore;
        PlayerPrefs.SetInt("TotalPoints", totalPoints);

        PlayerPrefs.Save();

        Debug.Log($"GAME OVER — Distance: {finalDistance}  Score: {finalScore}");
        Debug.Log("Tap to restart");

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        HUD hud = FindObjectOfType<HUD>();
        if (hud != null)
            hud.showGameOverPanel(finalScore);
    }

    public void OnPlayButtonPressed()
    {
        if (CurrentState != State.Idle) return;
        StartRun();
    }

    public void AddBonus(int amount)
    {
        score += amount;
    }

    public void RestartGame()
    {
        if (AdsManager.Instance != null && AdsManager.Instance.IsInterstitialAdLoaded())
        {
            // Show interstitial and reload scene when ad is closed
            AdsManager.Instance.ShowInterstitialAd(() =>
            {
                // This runs immediately after the player closes the ad
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            });
        }
        else
        {
            // If no ad is loaded, reload immediately
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }


}
