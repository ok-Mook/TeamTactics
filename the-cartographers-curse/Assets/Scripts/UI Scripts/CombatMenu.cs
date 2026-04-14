using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.Tilemaps;
using System.Collections;


public class CombatMenu : MonoBehaviour
{
    [SerializeField] private UIDocument combatMenu;
    
    private Label tooltipLabel;
    private IVisualElementScheduledItem tooltipSchedule;
    private UnitAbility hoveredAbility;
    private const int TooltipDelayMs = 250;
    private Vector2 lastPointerPosition;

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
        
        // Tooltip
        tooltipLabel = new Label();
        tooltipLabel.name = "AbilityTooltip";
        tooltipLabel.style.position = Position.Absolute;
        tooltipLabel.style.display = DisplayStyle.None;
        tooltipLabel.style.whiteSpace = WhiteSpace.Normal;
        tooltipLabel.style.maxWidth = 220;
        tooltipLabel.pickingMode = PickingMode.Ignore; // prevents tooltip from blocking hover
        tooltipLabel.AddToClassList("ability-tooltip");
        
        
        root.Add(tooltipLabel);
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
        HideTooltip();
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
        HideTooltip();
    }
    
    public IEnumerator PositionNearUnit(Transform unit, float time)
    {
        yield return new WaitForSeconds(time);
        DisplayMenu();
        Camera cam = Camera.main;
        Vector3 viewPos = RuntimePanelUtils.CameraTransformWorldToPanel(root.panel, unit.position, cam);
        menuContainer.style.translate = new Translate(viewPos.x, viewPos.y - 20, 0);
        Debug.Log(viewPos);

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
            
            var textElement = abilityButton.Q<Label>();
            if (textElement != null)
            {
                textElement.style.paddingLeft = 50;
            }
            
            //TODO : Add ability images -- fix formatting. 
            abilityButton.RegisterCallback<PointerEnterEvent>(evt =>
            {
                hoveredAbility = ability;
                lastPointerPosition = evt.position;

                tooltipSchedule?.Pause();
                tooltipSchedule = root.schedule.Execute(() =>
                {
                    if (hoveredAbility == ability)
                    {
                        ShowTooltip(ability.description, lastPointerPosition);
                    }
                }).StartingIn(TooltipDelayMs);
            });

            abilityButton.RegisterCallback<PointerMoveEvent>(evt =>
            {
                lastPointerPosition = evt.position;
                if (tooltipLabel.style.display == DisplayStyle.Flex)
                {
                    MoveTooltip(evt.position);
                }
            });

            abilityButton.RegisterCallback<PointerLeaveEvent>(evt =>
            {
                hoveredAbility = null;
                tooltipSchedule?.Pause();
                HideTooltip();
            });
            
            
            abilitiesList.Add(abilityButton);
        }
    }
    
    private void ShowTooltip(string text, Vector2 position)
    {
        tooltipLabel.text = text;
        tooltipLabel.style.display = DisplayStyle.Flex;
        tooltipLabel.BringToFront();
        MoveTooltip(position);
    }

    private void HideTooltip()
    {
        tooltipLabel.style.display = DisplayStyle.None;
    }

    private void MoveTooltip(Vector2 position)
    {
        float offsetX = 18f;
        float offsetY = 10f;

        tooltipLabel.style.left = position.x + offsetX;
        tooltipLabel.style.top = position.y + offsetY;
    }

}