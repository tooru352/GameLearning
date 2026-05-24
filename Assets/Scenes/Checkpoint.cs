using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] bool isActivated = false;
    [SerializeField] Color activatedColor = Color.green;
    [SerializeField] Color inactiveColor = Color.gray;
    
    private SpriteRenderer spriteRenderer;
    
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        UpdateVisual();
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !isActivated)
        {
            ActivateCheckpoint();
            
            // Deactivate other checkpoints
            Checkpoint[] allCheckpoints = FindObjectsOfType<Checkpoint>();
            foreach (Checkpoint cp in allCheckpoints)
            {
                if (cp != this)
                    cp.DeactivateCheckpoint();
            }
            
            // Save checkpoint position
            CheckpointManager.Instance?.SetCheckpoint(transform.position);
        }
    }
    
    public void ActivateCheckpoint()
    {
        isActivated = true;
        UpdateVisual();
        Debug.Log("Checkpoint activated!");
    }
    
    public void DeactivateCheckpoint()
    {
        isActivated = false;
        UpdateVisual();
    }
    
    void UpdateVisual()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = isActivated ? activatedColor : inactiveColor;
        }
    }
}
