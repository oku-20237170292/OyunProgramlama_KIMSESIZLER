using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement; 

public class GameOver : MonoBehaviour
{
    public static GameOver Instance;

    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TMP_Text gameOverText;

    private void Awake()
    {

        Instance = this;

        if (gameOverPanel == null)
        {
            gameOverPanel = GameObject.Find("Game Over Panel");
        }

        if (gameOverText == null)
        {
            gameOverText = GameObject.Find("Game Over Text")?.GetComponent<TMP_Text>();
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
        else
        {
            Debug.LogWarning("GameOver paneli atanmadı veya sahnede bulunamadı.");
        }
    }

    public void TriggerGameOver()
    {
        Debug.Log("GameOver.TriggerGameOver çağrıldı");
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            Debug.Log("GameOver paneli aktif edildi.");
        }
        else
        {
            Debug.LogError("GameOver tetiklendi ama panel referansı yok.");
        }
        Time.timeScale = 0f; 
    }

    public void Restart()
    {
        Debug.Log("GameOver: Restart çağrıldı");
        
        Time.timeScale = 1f; 

        StartFreezer.SetStartImmediately();

        SceneManager.LoadScene(SceneManager.GetActiveScene().name, LoadSceneMode.Single);

        StartCoroutine(EnsureGameRestarted());
    }
    
    private System.Collections.IEnumerator EnsureGameRestarted()
    {
        yield return null;
        
        if (Time.timeScale == 0f)
        {
            Debug.LogWarning("GameOver: Oyun hala donmuş, çözülüyor...");
            Time.timeScale = 1f;
        }
    }
}