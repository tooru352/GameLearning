using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] int maxHealth = 3;
    [SerializeField] float invincibilityTime = 1f;
    
    private int currentHealth;
    private float invincibilityTimer;
    private SpriteRenderer spriteRenderer;
    
    void Start()
    {
        currentHealth = maxHealth;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    
    void Update()
    {
        if (invincibilityTimer > 0)
        {
            invincibilityTimer -= Time.deltaTime;
            
            // Blink effect
            if (spriteRenderer != null)
            {
                Color color = spriteRenderer.color;
                color.a = Mathf.PingPong(Time.time * 10, 1);
                spriteRenderer.color = color;
            }
        }
        else if (spriteRenderer != null)
        {
            Color color = spriteRenderer.color;
            color.a = 1;
            spriteRenderer.color = color;
        }
    }
    
    public void TakeDamage(int damage)
    {
        if (invincibilityTimer <= 0)
        {
            currentHealth -= damage;
            invincibilityTimer = invincibilityTime;
            
            GameManager.Instance?.UpdateHealth(currentHealth);
            
            if (currentHealth <= 0)
            {
                Die();
            }
        }
    }
    
    public void Heal(int amount)
    {
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        GameManager.Instance?.UpdateHealth(currentHealth);
    }
    
    void Die()
    {
        Debug.Log("Player Died!");
        gameObject.SetActive(false);
        
        // Respawn at checkpoint after delay
        Invoke("RespawnAtCheckpoint", 1f);
    }
    
    void RespawnAtCheckpoint()
    {
        CheckpointManager.Instance?.RespawnPlayer();
    }
    
    public void Respawn()
    {
        currentHealth = maxHealth;
        invincibilityTimer = invincibilityTime;
        GameManager.Instance?.UpdateHealth(currentHealth);
    }
}
