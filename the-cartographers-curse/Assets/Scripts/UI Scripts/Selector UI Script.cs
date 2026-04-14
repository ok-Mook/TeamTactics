using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class SelectorUIScript : MonoBehaviour
{
    [SerializeField] private UIDocument SelectorUI;

    private VisualElement root;

    public class UnitUI
    {
        public VisualElement root;
        public Button left;
        public Button right;
        public Label label;
        public Label description;
        public int index;
    }

    private Button backButton;

    public readonly List<UnitUI> units = new();

    // yknow in hindsight it doesn't really make sense to use a dictionary for this
    private readonly Dictionary<int, (string name, string description)> classNames = new()
    {
        {0, ("Adventurer", "An all-rounder. Not bad in any stats but not particularly great either. Starts with a melee and ranged weapon.")},
        {1, ("Fighter", "Strong, durable, and fierce, but limited in range. Only starts with melee weapon.")},
        {2, ("Ranger", "Nimble but a little bit frail, provides good support from a backline. Starts with a ranged weapon")},
        {3, ("Mage", "Gifted in the art of magic, frail but starts with a blast spell and a heal spell.")}
    };

    public bool isOpen = false;

    void OnEnable()
    {
        root = SelectorUI.rootVisualElement;
        units.Clear();

        for (int i = 1; i <= 4; i++)
        {
            var unitRoot = root.Q<VisualElement>($"Unit{i}");

            var unit = new UnitUI
            {
                root = unitRoot,
                left = unitRoot.Q<Button>("Left"),
                right = unitRoot.Q<Button>("Right"),
                label = unitRoot.Q<Label>("Class"),
                description = unitRoot.Q<Label>("Description"),
                index = 0
            };
            unit.label.text = classNames[unit.index].name;
            unit.description.text = classNames[unit.index].description;

            unit.left.clicked += () => ChangeIndex(unit, -1);
            unit.right.clicked += () => ChangeIndex(unit, +1);

            units.Add(unit);
        }

        backButton = root.Q<Button>("Back");
        backButton.clicked += () => HideUI();
    }

    private void ChangeIndex(UnitUI unit, int direction)
    {
        unit.index = (unit.index + direction + 4) % 4;
        unit.label.text = classNames[unit.index].name;
        unit.description.text = classNames[unit.index].description;
    }

    public void HideUI()
    {
        root.style.display = DisplayStyle.None;
        isOpen = false;
    }

    public void ShowUI()
    {
        root.style.display = DisplayStyle.Flex;
        isOpen = true;
    }
}