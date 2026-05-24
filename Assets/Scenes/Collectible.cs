using UnityEngine;

public class Collectible : MonoBehaviour
{
    [SerializeField] int scoreValue = 10;
    [SerializeField] AudioClip collectSound;
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Add score
            GameManager.Instance?.AddScore(scoreValue);
            
            // Play sound
            if (collectSound != null)
                AudioSource.PlayClipAtPoint(collectSound, transform.position);
            
            // Destroy collectible
            Destroy(gameObject);
        }
    }
}
