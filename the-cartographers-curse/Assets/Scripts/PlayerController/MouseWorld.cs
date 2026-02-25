using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

public class MouseWorld : MonoBehaviour
{
    [SerializeField] private Camera globalCam;
    [SerializeField] private Tilemap tilemap;
    

    public Vector3 GetMouseWorldOnTilemapPlane()
    {
        Vector2 mouse = Mouse.current.position.ReadValue();
        Ray ray = globalCam.ScreenPointToRay(mouse);
    
        Plane p = new Plane(tilemap.transform.forward, tilemap.transform.position);
    
        if (p.Raycast(ray, out float enter))
            return ray.GetPoint(enter);
    
        return Vector3.zero;
    }
}