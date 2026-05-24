using UnityEngine;

public class Trampoline : MonoBehaviour
{
    [SerializeField] float bounceForce = 20f;
    [SerializeField] AudioClip bounceSound;
    
    private Animator animator;
    
    void Start()
    {
        animator = GetComponent<Animator>();
    }
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Rigidbody2D rb = collision.gameObject.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.velocity = new Vector2(rb.velocity.x, bounceForce);
                
                // Play animation
                if (animator != null)
                    animator.SetTrigger("Bounce");
                
                // Play sound
                if (bounceSound != null)
                    AudioSource.PlayClipAtPoint(bounceSound, transform.position);
            }
        }
    }
}
