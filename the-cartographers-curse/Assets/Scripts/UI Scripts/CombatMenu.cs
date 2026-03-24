using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.Tilemaps;


public class CombatMenu : MonoBehaviour
{
    [SerializeField] private UIDocument combatMenu;

    private VisualElement root;
    private VisualElement menuContainer;
    private VisualElement mainCombatPanel;
    private VisualElement abilitiesPanel;
    private VisualElement abilitiesList;
    
    
    private Button backButton;
    private Button moveButton;
    private Button abilitiesButton;
    private Button itemsButton;
    private Button waitButton;
    
    public event System.Action MovePressed;
    public event System.Action AbilitiesPressed;
    public event System.Action WaitPressed;
    public event System.Action ItemsPressed;
    public event System.Action<UnitAbility> AbilitySelected;

    // Q<T>("Name") : Finds by name
    // Q<T>(className: "some-class") Finds by class
    private void Awake()
    {
        if (combatMenu == null) combatMenu = GetComponent<UIDocument>();
        root = combatMenu.rootVisualElement;

        // Visual Elements
        menuContainer = root.Q<VisualElement>("MenuContainer"); // Acts as menu anchor
        mainCombatPanel = root.Q<VisualElement>("MainCombatPanel");
        abilitiesPanel = root.Q<VisualElement>("AbilitiesPanel"); // Abiltiies Container
        abilitiesList = root.Q<VisualElement>("AbilitiesList"); // Abilties Dynamic List

        // Buttons
        moveButton = root.Q<Button>("MoveButton");
        abilitiesButton = root.Q<Button>("AbilitiesButton");
        itemsButton = root.Q<Button>("ItemsButton");
        waitButton = root.Q<Button>("WaitButton");
        backButton = root.Q<Button>("BackButton");
        
        // Start Hidden
        menuContainer.style.display = DisplayStyle.None;
        mainCombatPanel.style.display = DisplayStyle.None;
        abilitiesPanel.style.display = DisplayStyle.None;
        
        // Invocations
        moveButton.clicked += () => MovePressed?.Invoke();
        abilitiesButton.clicked += () => AbilitiesPressed?.Invoke();
        waitButton.clicked += () => WaitPressed?.Invoke();
        itemsButton.clicked += () => ItemsPressed?.Invoke();
        backButton.clicked += DisplayMainCombatMenu;
    }

    public void DisplayMenu()
    {
        menuContainer.style.display = DisplayStyle.Flex;
        DisplayMainCombatMenu();
    }

    public void DisplayMainCombatMenu()
    {
        //Debug.Log("DisplayingMainCombatMenu....");
        mainCombatPanel.style.display = DisplayStyle.Flex;
        abilitiesPanel.style.display = DisplayStyle.None;
    }

    public void DisplayAbilitiesMenu()
    {
        //Debug.Log("DisplayingAbilitiesMenu....");
        mainCombatPanel.style.display = DisplayStyle.None;
        abilitiesPanel.style.display = DisplayStyle.Flex;
    }
    
    public void HideMenu()
    {
        menuContainer.style.display = DisplayStyle.None;
    }
    
    // TODO : FIX
    public void PositionNearUnit(Transform unit, Camera worldCam)
    {
        //Debug.Log("Unit Position: {" + unit.position + "}");
        // Convert World Pos to Screen Pos via Tilemap bounds (Top left [0, 0]) Measured in pixels
        Vector3 screen = worldCam.WorldToScreenPoint(unit.position);
        //Debug.Log("Unit Screen Position: {" + screen + "}");
        // Transforms a screen absolute position to its equivalent local coordinate on given panel.
        Vector2 menuPos = RuntimePanelUtils.ScreenToPanel(menuContainer.panel, screen);
        //Debug.Log("Menu Position: {" + menuPos.x + ", "+ menuPos.y + "}");
        //float w = menuContainer.worldBound.width;
        //float h = menuContainer.worldBound.height;
        //Debug.Log("Menu Container World Bounds: {" + w + ":" + h + "}");

        //float panelW = menuContainer.panel.visualTree.worldBound.width;
        //float panelH = menuContainer.panel.visualTree.worldBound.height;
        //Debug.Log("Menu Container Panel VisualTree: {" + panelW + ":" + panelH + "}");

        // TODO : Fix pos ! 
        // TODO : Add flip logic
        float x = menuPos.x;
        float y = menuPos.y;
        //Debug.Log("Menu Container Calc'd Position: {" + x + ":" + y + "}");
        
        menuContainer.style.left = x;
        menuContainer.style.top = y;
    }

    public void PositionInCenter()
    {
        Vector2 screenCenter = new Vector2(Screen.width / 2f, Screen.height / 2f);

        Vector2 panelPos = RuntimePanelUtils.ScreenToPanel(menuContainer.panel, screenCenter);

        menuContainer.style.left = panelPos.x;
        menuContainer.style.top = panelPos.y;
    }

    // TODO : Implement (Disables buttons visually when already acted)
    public void SetActionAvailability(bool canMove, bool canAct, bool canUseItems, bool canWait)
    {
        moveButton.SetEnabled(canMove);
        abilitiesButton.SetEnabled(canAct);
        itemsButton.SetEnabled(canUseItems);
        waitButton.SetEnabled(canWait);
    }

    public void PopulateAbilities(Unit unit)
    {
        abilitiesList.Clear();
        if (unit == null) return;

        foreach (UnitAbility ability in unit.Abilities)
        {
            // Create button that when clicked fires abilityselected event
            Button abilityButton = new Button(() => AbilitySelected?.Invoke(ability));
            abilityButton.text = ability.abilityName;
            abilityButton.AddToClassList("unity-button--with-icon");
            Image icon = new Image();
            icon.image = ability.icon;
            icon.AddToClassList("unity-image");
            abilityButton.Insert(0, icon); // Inserts before Text
            abilitiesList.Add(abilityButton);
        }
    }

}