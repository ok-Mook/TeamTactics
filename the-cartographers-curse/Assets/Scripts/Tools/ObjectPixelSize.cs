using UnityEngine;

public class ObjectPixelSize : MonoBehaviour
{
    public GameObject target;

    private Camera cam;
    
    void Start()
    {
        cam = Camera.main;
        if (cam == null) return;
        Vector2 pixelSize = CalculateObjectPixelSize(target);
    }

    /*
    public Vector2 CalculateObjectPixelSize(GameObject object) {
        Renderer renderer = object.GetComponent<Renderer>();
        Bounds bounds = renderer.bounds;
        
        // Convert the min and max corners of the bounds to screen space
        Vector3 screenMin = cam.WorldToScreenPoint(bounds.min);
        Vector3 screenMax = cam.WorldToScreenPoint(bounds.max);
        
        // The difference in the screen space coordinates is the pixel size
        float screenWidth = screenMax.x - screenMin.x;
        float screenHeight = screenMax.y - screenMin.y;
        
        // Return the absolute width and height in pixels
        return new Vector2(Mathf.Abs(screenWidth), Mathf.Abs(screenHeight));
    }
    */
        
}
