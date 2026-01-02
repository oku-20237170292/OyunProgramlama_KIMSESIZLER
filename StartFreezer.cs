using UnityEngine;

public class StartFreezer : MonoBehaviour
{
    private static bool shouldStartImmediately = false;
    void Awake()
    {
        if (shouldStartImmediately)
        {
            Time.timeScale = 1f;
            shouldStartImmediately = false;
            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.ResetScore();
            }
            Debug.Log("Menüden geldi - Oyun direkt başlatıldı!");
            return;
        }
        Time.timeScale = 0f;
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.ResetScore();
        }       
        Debug.Log("Oyun donduruldu - Başla butonuna basın!");
    }
    public void StartGame()
    {
        Time.timeScale = 1f;
        Debug.Log("Oyun başlatıldı!");
    }
    public static void SetStartImmediately()
    {
        shouldStartImmediately = true;
        Debug.Log("StartFreezer: Menüden başlatma bayrağı ayarlandı");
    }
}