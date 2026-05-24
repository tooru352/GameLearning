using UnityEngine;

public class FallingPlatform : MonoBehaviour
{
    [SerializeField] float fallDelay = 0.5f;
    [SerializeField] float respawnDelay = 3f;
    
    private Vector3 startPosition;
    private Rigidbody2D rb;
    private bool isFalling = false;
    
    void Start()
    {
        startPosition = transform.position;
        rb = GetComponent<Rigidbody2D>();
        if (rb != null)
            rb.bodyType = RigidbodyType2D.Kinematic;
    }
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && !isFalling)
        {
            Invoke("Fall", fallDelay);
        }
    }
    
    void Fall()
    {
        isFalling = true;
        if (rb != null)
            rb.bodyType = RigidbodyType2D.Dynamic;
        
        Invoke("Respawn", respawnDelay);
    }
    
    void Respawn()
    {
        transform.position = startPosition;
        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.velocity = Vector2.zero;
        }
        isFalling = false;
    }
}
