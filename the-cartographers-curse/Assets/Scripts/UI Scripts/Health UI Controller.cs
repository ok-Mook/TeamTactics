using UnityEngine;
using UnityEngine.UIElements;
using PrimeTween;

public class HealthUIController : MonoBehaviour
{
    [SerializeField] private UIDocument HealthUI;

    
    private Unit currentPlayerUnit;
    private Unit currentEnemyUnit;
    
    
    // Hierarchy Elements for different UI collections
    private VisualElement root;
    private VisualElement playerElements;
    private VisualElement enemyElements;

    // Player UI Elements
    private Label playerHPText;
    private Label playerLevelText;
    private Label playerExpText;
    private Image playerTypeIcon;

    // Player Stat Elements
    private VisualElement playerStatTray;
    private Button playerStatView;
    private bool isPDown = false;
    private Label pStr;
    private Label pEnd;
    private Label pInt;
    private Label pAgi;
    private Label pDex;

    private Label pStrPlus;
    private Label pEndPlus;
    private Label pIntPlus;
    private Label pAgiPlus;
    private Label pDexPlus;

    // Enemy UI Elements
    private Label enemyHPText;
    private Label enemyExpYield;
    private Image enemyTypeIcon;

    // Enemy Stat Elements
    private VisualElement enemyStatTray;
    private Button enemyStatView;
    private bool isEDown = false;
    private Label eStr;
    private Label eEnd;
    private Label eInt;
    private Label eAgi;
    private Label eDex;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        root = HealthUI.rootVisualElement;
        // root.pickingMode = PickingMode.Ignore; // Ignore Clicks for now.
        playerElements = root.Q<VisualElement>("PlayerDisplay");
        enemyElements = root.Q<VisualElement>("EnemyDisplay");

        // Player UI Elements
        playerHPText = playerElements.Q<Label>("PlayerHealthLabel");
        playerLevelText = playerElements.Q<Label>("PlayerLevel");
        playerExpText = playerElements.Q<Label>("PlayerEXP");
        playerTypeIcon = playerElements.Q<Image>("PlayerTypeIcon");

        // Player Stat Tray Elements (this one gonna be big)
        playerStatTray = playerElements.Q<VisualElement>("StatTray");
        playerStatView = playerStatTray.Q<Button>("PStatDisplayButton");
        pStr = playerStatTray.Q<Label>("STR");
        pEnd = playerStatTray.Q<Label>("END");
        pInt = playerStatTray.Q<Label>("INT");
        pAgi = playerStatTray.Q<Label>("AGI");
        pDex = playerStatTray.Q<Label>("DEX");

        pStrPlus = playerStatTray.Q<Label>("STRPLUS");
        pEndPlus = playerStatTray.Q<Label>("ENDPLUS");
        pIntPlus = playerStatTray.Q<Label>("INTPLUS");
        pAgiPlus = playerStatTray.Q<Label>("AGIPLUS");
        pDexPlus = playerStatTray.Q<Label>("DEXPLUS");

        playerStatView.clicked += () => DisplayPlayerStats();

        // Enemy UI Elements
        enemyHPText = enemyElements.Q<Label>("EnemyHealthLabel");
        enemyExpYield = enemyElements.Q<Label>("EnemyEXP");
        enemyTypeIcon = enemyElements.Q<Image>("EnemyTypeIcon");

        // Enemy Stat Tray
        enemyStatTray = enemyElements.Q<VisualElement>("StatTray");
        enemyStatView = enemyStatTray.Q<Button>("EStatDisplayButton");
        eStr = enemyStatTray.Q<Label>("STR");
        eEnd = enemyStatTray.Q<Label>("END");
        eInt = enemyStatTray.Q<Label>("INT");
        eAgi = enemyStatTray.Q<Label>("AGI");
        eDex = enemyStatTray.Q<Label>("DEX");

        enemyStatView.clicked += () => DisplayEnemyStats();

        HideAllPlus();

        HideUI();
    }
    
    void Update()
    {
        if (currentPlayerUnit != null)
        {
            playerHPText.text = "Player HP: " + currentPlayerUnit.currentHP + "/" + currentPlayerUnit.maxHP;
            playerLevelText.text = "Level " + currentPlayerUnit.level;
            playerExpText.text = "Exp: " + currentPlayerUnit.currExp + "/" + currentPlayerUnit.maxExp;
        }

        if (currentEnemyUnit != null)
        {
            enemyHPText.text = "Enemy HP: " + currentEnemyUnit.currentHP + "/" + currentEnemyUnit.maxHP;
            enemyExpYield.text = "Drops " + currentEnemyUnit.expYield + " EXP";
        }
    }

    public void HideUI()
    {
        HidePlayerUI();
        HideEnemyUI();
    }
    public void HidePlayerUI()
    {
        currentPlayerUnit = null;
        playerElements.style.display = DisplayStyle.None;
        if(isPDown) DisplayPlayerStats();
    }
    public void HideEnemyUI()
    {
        currentEnemyUnit = null;
        enemyElements.style.display = DisplayStyle.None;
        if(isEDown) DisplayPlayerStats();
    }

    public void SetPlayerHP(Unit selectedUnit)
    {
        currentPlayerUnit = selectedUnit;
        playerElements.style.display = DisplayStyle.Flex;
        playerHPText.text = "Player HP: " + selectedUnit.currentHP + "/" + selectedUnit.maxHP;
        playerLevelText.text = "Level " + selectedUnit.level;
        playerExpText.text = "Exp: " + selectedUnit.currExp + "/" + selectedUnit.maxExp;

        switch(selectedUnit.Type)
        {
            case Type.Revanent:
                playerTypeIcon.sprite = Resources.Load<Sprite>("Test Sprites/TypeIcons/Revenant");
                break;
            case Type.Robber:
                playerTypeIcon.sprite = Resources.Load<Sprite>("Test Sprites/TypeIcons/Robber");
                break;
            case Type.Templar:
                playerTypeIcon.sprite = Resources.Load<Sprite>("Test Sprites/TypeIcons/Templar");
                break;
            case Type.Skeleton:
                playerTypeIcon.sprite = Resources.Load<Sprite>("Test Sprites/TypeIcons/Skeleton");
                break;
            case Type.Shade:
                playerTypeIcon.sprite = Resources.Load<Sprite>("Test Sprites/TypeIcons/Spectre");
                break;
        }
        // Set Stats
        pStr.text = "STR: " + selectedUnit.STR;
        pEnd.text = "END: " + selectedUnit.END;
        pInt.text = "INT: " + selectedUnit.INT;
        pAgi.text = "AGI: " + selectedUnit.AGI;
        pDex.text = "DEX: " + selectedUnit.DEX;

    }

    public void SetEnemyHP(Unit selectedUnit)
    {
        currentEnemyUnit = selectedUnit;
        enemyElements.style.display = DisplayStyle.Flex;
        enemyHPText.text = "Enemy HP: " + selectedUnit.currentHP + "/" + selectedUnit.maxHP;
        enemyExpYield.text = "Drops " + selectedUnit.expYield + " EXP";

        switch(selectedUnit.Type)
        {
            case Type.Revanent:
                enemyTypeIcon.sprite = Resources.Load<Sprite>("Test Sprites/TypeIcons/Revenant");
                break;
            case Type.Robber:
                enemyTypeIcon.sprite = Resources.Load<Sprite>("Test Sprites/TypeIcons/Robber");
                break;
            case Type.Templar:
                enemyTypeIcon.sprite = Resources.Load<Sprite>("Test Sprites/TypeIcons/Templar");
                break;
            case Type.Skeleton:
                enemyTypeIcon.sprite = Resources.Load<Sprite>("Test Sprites/TypeIcons/Skeleton");
                break;
            case Type.Shade:
                enemyTypeIcon.sprite = Resources.Load<Sprite>("Test Sprites/TypeIcons/Spectre");
                break;
        }
        // Set Stats
        eStr.text = "STR: " + selectedUnit.STR;
        eEnd.text = "END: " + selectedUnit.END;
        eInt.text = "INT: " + selectedUnit.INT;
        eAgi.text = "AGI: " + selectedUnit.AGI;
        eDex.text = "DEX: " + selectedUnit.DEX;
    }

    public void DisplayPlayerStats()
    {
        if(!isPDown)
        {
            Tween.Position(playerStatTray.transform, playerStatTray.transform.position + new Vector3(0, 240, 0), 0.5f);    
        } else
        {
            Tween.Position(playerStatTray.transform, playerStatTray.transform.position - new Vector3(0, 240, 0), 0.5f);
        }
        isPDown = !isPDown;
    }

    public void DisplayEnemyStats()
    {
        if(!isEDown)
        {
            Tween.Position(enemyStatTray.transform, enemyStatTray.transform.position + new Vector3(0, 240, 0), 0.5f);    
        } else
        {
            Tween.Position(enemyStatTray.transform, enemyStatTray.transform.position - new Vector3(0, 240, 0), 0.5f);
        }
        isEDown = !isEDown;
    }

    public void ShowPlus(string stat)
    {
        switch (stat)
        {
            case "STR":
                pStrPlus.style.display = DisplayStyle.Flex;
                break;
            case "END":
                pEndPlus.style.display = DisplayStyle.Flex;
                break;
            case "INT":
                pIntPlus.style.display = DisplayStyle.Flex;
                break;
            case "AGI":
                pAgiPlus.style.display = DisplayStyle.Flex;
                break;
            case "DEX":
                pDexPlus.style.display = DisplayStyle.Flex;
                break;
        }
    }
    public void HideAllPlus()
    {
        pStrPlus.style.display = DisplayStyle.None;
        pEndPlus.style.display = DisplayStyle.None;
        pIntPlus.style.display = DisplayStyle.None;
        pAgiPlus.style.display = DisplayStyle.None;
        pDexPlus.style.display = DisplayStyle.None;
    }

    // helper functions for tutorial
    public bool GetPDown()
    {
        return isPDown;
    }

}
