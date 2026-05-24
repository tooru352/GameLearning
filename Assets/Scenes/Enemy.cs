using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] float moveSpeed = 2f;
    [SerializeField] Transform pointA;
    [SerializeField] Transform pointB;
    [SerializeField] int damage = 1;
    
    private Vector3 targetPosition;
    
    void Start()
    {
        if (pointA != null)
            targetPosition = pointA.position;
    }
    
    void Update()
    {
        if (pointA != null && pointB != null)
        {
            // Move between two points
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
            
            // Switch target when reached
            if (Vector3.Distance(transform.position, targetPosition) < 0.1f)
            {
                targetPosition = targetPosition == pointA.position ? pointB.position : pointA.position;
                
                // Flip sprite
                Vector3 scale = transform.localScale;
                scale.x *= -1;
                transform.localScale = scale;
            }
        }
    }
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // Check if player jumped on enemy
            if (collision.contacts[0].normal.y > 0.5f)
            {
                // Player killed enemy
                Destroy(gameObject);
            }
            else
            {
                // Enemy damages player
                PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
                if (playerHealth != null)
                    playerHealth.TakeDamage(damage);
            }
        }
    }
}
