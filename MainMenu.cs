using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private TMP_Text bestScoreText;
    
    private void Start()
    {
        if (bestScoreText == null)
        {
            bestScoreText = GameObject.Find("Best Score Text")?.GetComponent<TMP_Text>();
        }
        UpdateBestScoreDisplay();
    }
    
    private void UpdateBestScoreDisplay()
    {
        if (bestScoreText != null)
        {
            int bestScore = PlayerPrefs.GetInt("BestScore", 0);
            bestScoreText.text = $"En İyi Skor: {bestScore}";
        }
    }
    
    public void PlayGame()
    {
        Debug.Log("MainMenu: PlayGame çağrıldı");
        Time.timeScale = 1f; 
        StartFreezer.SetStartImmediately();
        Debug.Log("MainMenu: SampleScene yükleniyor...");
        SceneManager.LoadScene("SampleScene", LoadSceneMode.Single);
        StartCoroutine(EnsureGameStarted());
    }
    
    private System.Collections.IEnumerator EnsureGameStarted()
    {

        yield return null;

        if (Time.timeScale == 0f)
        {
            Debug.LogWarning("MainMenu: Oyun hala donmuş, çözülüyor...");
            Time.timeScale = 1f;
        }
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}