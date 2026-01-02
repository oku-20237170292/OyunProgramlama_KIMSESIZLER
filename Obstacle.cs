using UnityEngine;

public class Obstacle : MonoBehaviour
{    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Border")
        {
            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.AddScore(1);
            }
            Destroy(this.gameObject);
        }

        else if(collision.CompareTag("Player") || collision.transform.root.CompareTag("Player"))
        {
            GameOver gameOverManager = null;

            if (GameOver.Instance != null)
            {
                gameOverManager = GameOver.Instance;
            }
            else
            {
                gameOverManager = FindFirstObjectByType<GameOver>();
                if (gameOverManager == null)
                {
                    gameOverManager = FindAnyObjectByType<GameOver>(FindObjectsInactive.Include);
                }
            }

            if (gameOverManager != null)
            {
                gameOverManager.TriggerGameOver(); 
            }

            Destroy(collision.gameObject); 
        }
    }
}