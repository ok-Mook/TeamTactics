using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.Tilemaps;


public class CombatMenu : MonoBehaviour
{
    [SerializeField] private UIDocument combatMenu;

    private VisualElement root;
    private VisualElement menu;
    private Button moveButton;
    private Button abilitiesButton;
    private Button itemsButton;
    private Button waitButton;
    
    public event System.Action MovePressed;
    public event System.Action AbilitiesPressed;
    public event System.Action WaitPressed;
    public event System.Action ItemsPressed;

    // Q<T>("Name") : Finds by name
    // Q<T>(className: "some-class") Finds by class
    private void Awake()
    {
        if (combatMenu == null) combatMenu = GetComponent<UIDocument>();
        root = combatMenu.rootVisualElement;

        menu = root.Q<VisualElement>("MenuContainer");

        // Buttons
        moveButton = root.Q<Button>("MoveButton");
        abilitiesButton = root.Q<Button>("AbilitiesButton");
        itemsButton = root.Q<Button>("ItemsButton");
        waitButton = root.Q<Button>("WaitButton");
        
        menu.style.display = DisplayStyle.None; // Start Hidden
        
        moveButton.clicked += () => MovePressed?.Invoke();
        abilitiesButton.clicked += () => AbilitiesPressed?.Invoke();
        waitButton.clicked += () => WaitPressed?.Invoke();
        itemsButton.clicked += () => ItemsPressed?.Invoke();
    }

    public void DisplayMenu()
    {
        menu.style.display = DisplayStyle.Flex;
    }

    public void HideMenu()
    {
        menu.style.display = DisplayStyle.None;
    }
    
    public void PositionNearUnit(Transform unit, Camera worldCam)
    {
        // Convert World Pos to Screen Pos via Tilemap bounds (Top left [0, 0]) Measured in pixels
        Vector3 screen = worldCam.WorldToScreenPoint(unit.position);
        // Transforms a screen absolute position to its equivalent local coordinate on given panel.
        Vector2 menuPos = RuntimePanelUtils.ScreenToPanel(menu.panel, screen);
        float w = menu.worldBound.width;
        float h = menu.worldBound.height;

        float panelW = menu.panel.visualTree.worldBound.width;
        float panelH = menu.panel.visualTree.worldBound.height;

        // TODO : Maybe add flip logic
        float x = menuPos.x + 5f;
        float y = menuPos.y;
        
        menu.style.left = x;
        menu.style.top = y;
    }

    public void SetActionAvailability(bool canMove, bool canAct, bool canUseItems, bool canWait)
    {
        moveButton.SetEnabled(canMove);
        abilitiesButton.SetEnabled(canAct);
        itemsButton.SetEnabled(canUseItems);
        waitButton.SetEnabled(canWait);
    }

}