using UnityEngine;
using UnityEngine.InputSystem;

public class MouseWorld : MonoBehaviour
{
    [SerializeField] private Camera cam;

    public Vector3 GetMouseWorldOnZ0()
    {
        Vector2 mouse = Mouse.current.position.ReadValue();
        Vector3 screen = new Vector3(mouse.x, mouse.y, -cam.transform.position.z);
        Vector3 world = cam.ScreenToWorldPoint(screen);
        world.z = 0f;
        return world;
    }
}