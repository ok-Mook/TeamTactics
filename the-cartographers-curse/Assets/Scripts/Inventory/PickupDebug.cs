using UnityEngine;

public class PickupDebug : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Potion touched by: " + other.name);
    }
}
