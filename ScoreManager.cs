using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text bestScoreText;
    
    private int score;
    private int bestScore;
    
    private const string BEST_SCORE_KEY = "BestScore";

    private void Awake()
    {
      
        Instance = this;

        if (scoreText == null)
        {
            scoreText = GameObject.Find("Score Text")?.GetComponent<TMP_Text>();
        }

        if (bestScoreText == null)
        {
            bestScoreText = GameObject.Find("Best Score Text")?.GetComponent<TMP_Text>();
        }

        LoadBestScore();
        
        UpdateUI();
    }

    public void AddScore(int amount)
    {
        score += amount;

        if (score > bestScore)
        {
            bestScore = score;
            SaveBestScore();
        }
        UpdateGameSpeed();
        UpdateUI();
    }
    private void UpdateGameSpeed()
    {
        float speedMultiplier = 1f + (score / 5f * 0.03f);
        speedMultiplier = Mathf.Clamp(speedMultiplier, 1f, 3f);
        CameraMovement cameraMovement = FindFirstObjectByType<CameraMovement>();
        if (cameraMovement != null)
        {
            cameraMovement.SetSpeedMultiplier(speedMultiplier);
        }
        ObstacleSpawner obstacleSpawner = FindFirstObjectByType<ObstacleSpawner>();
        if (obstacleSpawner != null)
        {
            obstacleSpawner.SetSpeedMultiplier(speedMultiplier);
        }
        float playerSpeedMultiplier = 1f + (score / 3f * 0.07f);
        playerSpeedMultiplier = Mathf.Clamp(playerSpeedMultiplier, 1f, 3f);
        Player_0 player = FindFirstObjectByType<Player_0>();
        if (player != null)
        {
            player.SetSpeedMultiplier(playerSpeedMultiplier);
        }
    }

    private void LoadBestScore()
    {
        bestScore = PlayerPrefs.GetInt(BEST_SCORE_KEY, 0);
    }

    private void SaveBestScore()
    {
        PlayerPrefs.SetInt(BEST_SCORE_KEY, bestScore);
        PlayerPrefs.Save();
    }

    public int GetCurrentScore()
    {
        return score;
    }

    public int GetBestScore()
    {
        return bestScore;
    }

    public void ResetScore()
    {
        score = 0;
        ResetGameSpeed();       
        UpdateUI();
    }
    private void ResetGameSpeed()
    {
        CameraMovement cameraMovement = FindFirstObjectByType<CameraMovement>();
        if (cameraMovement != null)
        {
            cameraMovement.SetSpeedMultiplier(1f);
        }
        
        ObstacleSpawner obstacleSpawner = FindFirstObjectByType<ObstacleSpawner>();
        if (obstacleSpawner != null)
        {
            obstacleSpawner.SetSpeedMultiplier(1f);
        }
        
        Player_0 player = FindFirstObjectByType<Player_0>();
        if (player != null)
        {
            player.SetSpeedMultiplier(1f);
        }
    }

    private void UpdateUI()
    {

        if (scoreText != null)
        {
            scoreText.text = $"Score: {score}";
        }
        else
        {
            Debug.LogWarning("ScoreManager: scoreText atanmadı.");
        }

        if (bestScoreText != null)
        {
            bestScoreText.text = $"Best: {bestScore}";
        }
    }
}