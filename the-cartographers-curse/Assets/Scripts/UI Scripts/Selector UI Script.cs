using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class SelectorUIScript : MonoBehaviour
{
    [SerializeField] private UIDocument SelectorUI;

    private VisualElement root;

    private class UnitUI
    {
        public VisualElement root;
        public Button left;
        public Button right;
        public Label label;
        public int index;
    }

    private Button backButton;

    private readonly List<UnitUI> units = new();

    // yknow in hindsight it doesn't really make sense to use a dictionary for this
    private readonly Dictionary<int, string> classNames = new()
    {
        {0, "Adventurer"},
        {1, "Fighter"},
        {2, "Ranger"},
        {3, "Mage"}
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
                index = 0
            };
            unit.label.text = classNames[unit.index];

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
        unit.label.text = classNames[unit.index];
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