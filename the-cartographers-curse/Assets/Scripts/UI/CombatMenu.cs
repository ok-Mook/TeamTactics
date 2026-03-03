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
    private Button waitButton;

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
        waitButton = root.Q<Button>("WaitButton");

        menu.style.display = DisplayStyle.None; // Start Hidden

        moveButton.clicked += () => Debug.Log("Move clicked");
        abilitiesButton.clicked += () => Debug.Log("Abilities clicked");
        waitButton.clicked += () => Debug.Log("Wait clicked");


    }

    public void DisplayMenu()
    {
        Debug.Log("Displaying CombatMenu");
        menu.style.display = DisplayStyle.Flex;
    }

    public void HideMenu()
    {
        Debug.Log("Hiding CombatMenu");
        menu.style.display = DisplayStyle.None;
    }
    
    public void PositionNearUnit(Transform unit, Camera worldCam)
    {
        // --- 1) Unit pixel height ---
        Bounds b = sr.bounds; // world-space bounds
        Vector3 topW = new Vector3(b.center.x, b.max.y, b.center.z);
        Vector3 botW = new Vector3(b.center.x, b.min.y, b.center.z);

        float topY = worldCam.WorldToScreenPoint(topW).y;
        float botY = worldCam.WorldToScreenPoint(botW).y;

        float unitPx = Mathf.Abs(topY - botY); // unit height in pixels

        // --- 2) Map that to a UI scale ---
        // Choose a "reference" unit size in pixels that corresponds to scale 1.
        const float referenceUnitPx = 64f;

        float scale = unitPx / referenceUnitPx;

        // Clamp so it never gets ridiculous
        scale = Mathf.Clamp(scale, 0.75f, 1.35f);

        // Apply scale
        menu.style.scale = new Scale(new Vector3(scale, scale, 1f));
        
        // Convert World Pos to Screen Pos via Tilemap bounds (Top left [0, 0]) Measured in pixels
        Vector3 screen = worldCam.WorldToScreenPoint(unit.position);
        // Transforms a screen absolute position to its equivalent local coordinate on given panel.
        Vector2 menuPos = RuntimePanelUtils.ScreenToPanel(menu.panel, screen);
        float w = menu.worldBound.width;
        float h = menu.worldBound.height;

        float panelW = menu.panel.visualTree.worldBound.width;
        float panelH = menu.panel.visualTree.worldBound.width;

        // TODO : Maybe add flip logic
        float x = menuPos.x + 8f;
        float y = menuPos.y * .5f;
        
        menu.style.left = x;
        menu.style.top = y;
    }


}