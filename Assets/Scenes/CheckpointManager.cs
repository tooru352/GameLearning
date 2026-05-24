using UnityEngine;

public class CheckpointManager : MonoBehaviour
{
    public static CheckpointManager Instance { get; private set; }
    
    private Vector3 lastCheckpointPosition;
    private Vector3 startPosition;
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            startPosition = player.transform.position;
            lastCheckpointPosition = startPosition;
        }
    }
    
    public void SetCheckpoint(Vector3 position)
    {
        lastCheckpointPosition = position;
    }
    
    public void RespawnPlayer()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            player.transform.position = lastCheckpointPosition;
            
            // Reset velocity
            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.velocity = Vector2.zero;
            }
            
            // Restore health
            PlayerHealth health = player.GetComponent<PlayerHealth>();
            if (health != null)
            {
                health.Respawn();
            }
            
            player.SetActive(true);
        }
    }
    
    public Vector3 GetLastCheckpoint()
    {
        return lastCheckpointPosition;
    }
}
