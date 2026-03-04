using Unity.AppUI.UI;
using UnityEngine;
using UnityEngine.UIElements;

public class HealthUIController : MonoBehaviour
{
    [SerializeField] private UIDocument HealthUI;

    // Hierarchy Elements for different UI collections
    private VisualElement root;
    private VisualElement playerElements;
    private VisualElement enemyElements;

    // Player UI Elements
    private Label playerHPText;

    // Enemy UI Elements
    private Label enemyHPText;
    
    // Damage Number
    private Label dmgNumber;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        root = HealthUI.rootVisualElement;
        playerElements = root.Q<VisualElement>("PlayerDisplay");
        enemyElements = root.Q<VisualElement>("EnemyDisplay");

        playerHPText = playerElements.Q<Label>("PlayerHealthLabel");
        enemyHPText = enemyElements.Q<Label>("EnemyHealthLabel");

        dmgNumber = root.Q<Label>("DamageNumber");

        dmgNumber.style.display = DisplayStyle.None;
        HideUI();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void HideUI()
    {
        HidePlayerUI();
        HideEnemyUI();
    }
    public void HidePlayerUI()
    {
        playerElements.style.display = DisplayStyle.None;
    }
    public void HideEnemyUI()
    {
        enemyElements.style.display = DisplayStyle.None;
    }

    public void SetPlayerHP(Unit selectedUnit)
    {
        playerElements.style.display = DisplayStyle.Flex;
        playerHPText.text = "Player HP: " + selectedUnit.CurrentHP + "/" + selectedUnit.MaxHP;
    }

    public void SetEnemyHP(Unit selectedUnit)
    {
        enemyElements.style.display = DisplayStyle.Flex;
        enemyHPText.text = "Enemy HP: " + selectedUnit.CurrentHP + "/" + selectedUnit.MaxHP;
    }

    
}
