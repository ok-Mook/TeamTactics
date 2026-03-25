using UnityEngine;
using UnityEngine.InputSystem;

public class InventoryToggleUI : MonoBehaviour
{
    public static bool IsInventoryOpen { get; private set; }
    public GameObject inventoryScreen;

    void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        if (inventoryScreen != null)
        {
            inventoryScreen.SetActive(false);
            IsInventoryOpen = false;
        }
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            ToggleInventory();
        }
    }

    public void ToggleInventory()
    {
        if (inventoryScreen == null) return;

        bool newState = !inventoryScreen.activeSelf;
        inventoryScreen.SetActive(newState);
        IsInventoryOpen = newState;
    }
}
