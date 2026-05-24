using UnityEngine;

public class ParallaxBackground : MonoBehaviour
{
    [SerializeField] Transform cameraTransform;
    [SerializeField] float parallaxEffectMultiplier = 0.5f;
    [SerializeField] bool infiniteHorizontal = true;
    
    private Vector3 lastCameraPosition;
    private float textureUnitSizeX;
    
    void Start()
    {
        if (cameraTransform == null)
            cameraTransform = Camera.main.transform;
        
        lastCameraPosition = cameraTransform.position;
        
        Sprite sprite = GetComponent<SpriteRenderer>().sprite;
        Texture2D texture = sprite.texture;
        textureUnitSizeX = texture.width / sprite.pixelsPerUnit;
    }
    
    void LateUpdate()
    {
        Vector3 deltaMovement = cameraTransform.position - lastCameraPosition;
        transform.position += new Vector3(deltaMovement.x * parallaxEffectMultiplier, deltaMovement.y * parallaxEffectMultiplier, 0);
        lastCameraPosition = cameraTransform.position;
        
        if (infiniteHorizontal)
        {
            if (Mathf.Abs(cameraTransform.position.x - transform.position.x) >= textureUnitSizeX)
            {
                float offsetPositionX = (cameraTransform.position.x - transform.position.x) % textureUnitSizeX;
                transform.position = new Vector3(cameraTransform.position.x + offsetPositionX, transform.position.y, transform.position.z);
            }
        }
    }
}
