using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    
    [SerializeField] int score = 0;
    [SerializeField] int lives = 3;
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    public void AddScore(int points)
    {
        score += points;
        Debug.Log("Score: " + score);
        // Update UI here
    }
    
    public void UpdateHealth(int health)
    {
        lives = health;
        Debug.Log("Health: " + lives);
        // Update UI here
    }
    
    public void GameOver()
    {
        Debug.Log("Game Over! Final Score: " + score);
        // Show game over screen
        Invoke("RestartGame", 2f);
    }
    
    public void RestartGame()
    {
        score = 0;
        lives = 3;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    
    public int GetScore() => score;
    public int GetLives() => lives;
}
