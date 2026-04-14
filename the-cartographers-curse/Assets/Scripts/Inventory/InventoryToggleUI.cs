using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class InventoryToggleUI : MonoBehaviour
{
    public static bool IsInventoryOpen { get; private set; }
    public GameObject inventoryScreen;

    [SerializeField] private InventoryUI inventoryUI;
    [SerializeField] private PlayerTurnController playerController;
    [SerializeField] private TurnController turnController;
    [SerializeField] private TutorialController tutorialController;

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
        /*if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            ToggleInventory();
        }*/
    }

    public void ToggleInventory()
    {
        if (inventoryScreen == null) return;

        if (inventoryScreen.activeSelf)
        {
            CloseInventory();
            return;
        }

        Unit selectedUnit;
        if(turnController.turn == Turn.Tutorial)
        {
            selectedUnit = tutorialController.GetSelectedUnit();
        } else
        {
            selectedUnit = playerController.GetSelectedUnit();
        }

        if (selectedUnit == null)
        {
            Debug.Log("No unit selected!");
            return;
        }

        if (selectedUnit.Inventory == null)
        {
            Debug.Log("Selected unit has no inventory!");
            return;
        }

        bool newState = !inventoryScreen.activeSelf;
        inventoryScreen.SetActive(newState);
        IsInventoryOpen = newState;
        inventoryUI.SetUnit(selectedUnit);

        if (newState)
        {
            inventoryUI.SetInventory(selectedUnit.Inventory);
        }
    }

    public void CloseInventory()
    {
        if (inventoryScreen == null) return;
        IsInventoryOpen = false;
        inventoryScreen.SetActive(false);
    }
}
