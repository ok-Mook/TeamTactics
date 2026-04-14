using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using System.Linq;

public class StatusIndicatorManager : MonoBehaviour
{
    [SerializeField] private UIDocument uiDocument;

    [Header("Cluster Layout")]
    [SerializeField] private Vector2 clusterOffset = new Vector2(-12f, -42f);
    [SerializeField] private Vector2 panelOffset = new Vector2(26f, -8f);

    private VisualElement root;

    // One compact cluster per unit
    private readonly Dictionary<Unit, VisualElement> unitClusters = new();

    // Shared expanded panel
    private VisualElement statusPanel;
    private VisualElement statusCardList;
    private HashSet<ActiveEffect> activeEffectSet = new();

    private void Awake()
    {
        if (uiDocument == null)
            uiDocument = FindFirstObjectByType<UIDocument>();

        if (uiDocument == null)
        {
            Debug.LogError("StatusIndicatorManager could not find a UIDocument.");
            enabled = false;
            return;
        }

        root = uiDocument.rootVisualElement;
        var statusRoot = root.Q<VisualElement>("StatusRoot");
        if (statusRoot != null)
        {
            statusRoot.pickingMode = PickingMode.Ignore;
        }

        CreateSharedStatusPanel();
    }

    private void LateUpdate()
    {
        if (root == null || root.panel == null)
            return;

        Unit[] units = FindObjectsByType<Unit>(FindObjectsSortMode.None);
        HashSet<Unit> liveUnits = new(units);

        CleanupMissingUnits(liveUnits);

        foreach (Unit unit in units)
        {
            if (unit == null || unit.ActiveEffects == null || unit.ActiveEffects.Count == 0)
            {
                HideUnitCluster(unit);
                continue;
            }

            EnsureUnitCluster(unit);
            UpdateUnitCluster(unit);
        }
    }

    private void CreateSharedStatusPanel()
    {
        statusPanel = new VisualElement();
        statusPanel.name = "StatusPanel";
        statusPanel.style.position = Position.Absolute;
        statusPanel.style.display = DisplayStyle.None;
        statusPanel.pickingMode = PickingMode.Ignore;
        statusPanel.AddToClassList("status-panel");

        statusCardList = new VisualElement();
        statusCardList.name = "StatusCardList";
        statusCardList.AddToClassList("status-card-list");
        statusPanel.pickingMode = PickingMode.Ignore;
        statusCardList.pickingMode = PickingMode.Ignore;

        statusPanel.Add(statusCardList);
        root.Add(statusPanel);
    }

    private void CleanupMissingUnits(HashSet<Unit> liveUnits)
    {
        List<Unit> toRemove = new();

        foreach (var kvp in unitClusters)
        {
            if (kvp.Key == null || !liveUnits.Contains(kvp.Key))
            {
                if (kvp.Value != null)
                    kvp.Value.RemoveFromHierarchy();

                toRemove.Add(kvp.Key);
            }
        }

        foreach (Unit unit in toRemove)
        {
            unitClusters.Remove(unit);
        }
    }

    private void HideUnitCluster(Unit unit)
    {
        if (unit == null)
            return;

        if (unitClusters.TryGetValue(unit, out var cluster))
            cluster.style.display = DisplayStyle.None;
    }

    private void EnsureUnitCluster(Unit unit)
    {
        if (unitClusters.ContainsKey(unit))
            return;

        VisualElement cluster = CreateClusterElement();
        cluster.userData = unit;

        root.Add(cluster);
        unitClusters[unit] = cluster;
    }

    private VisualElement CreateClusterElement()
    {
        VisualElement cluster = new VisualElement();
        cluster.name = "StatusCluster";
        cluster.style.position = Position.Absolute;
        cluster.pickingMode = PickingMode.Position;
        cluster.AddToClassList("status-cluster");

        Image icon0 = new Image();
        icon0.name = "StatusIcon0";
        icon0.AddToClassList("status-cluster-icon");
        icon0.AddToClassList("icon-a");
        icon0.pickingMode = PickingMode.Ignore;
        cluster.Add(icon0);

        Image icon1 = new Image();
        icon1.name = "StatusIcon1";
        icon1.AddToClassList("status-cluster-icon");
        icon1.AddToClassList("icon-b");
        icon1.pickingMode = PickingMode.Ignore;
        cluster.Add(icon1);

        Image icon2 = new Image();
        icon2.name = "StatusIcon2";
        icon2.AddToClassList("status-cluster-icon");
        icon2.AddToClassList("icon-c");
        icon2.pickingMode = PickingMode.Ignore;
        cluster.Add(icon2);

        cluster.RegisterCallback<PointerEnterEvent>(OnClusterEnter);
        cluster.RegisterCallback<PointerMoveEvent>(OnClusterMove);
        cluster.RegisterCallback<PointerLeaveEvent>(OnClusterLeave);

        return cluster;
    }

    private void UpdateUnitCluster(Unit unit)
    {
        if (!unitClusters.TryGetValue(unit, out var cluster))
            return;

        cluster.style.display = DisplayStyle.Flex;
        UpdateClusterPosition(unit, cluster);
        PopulateCluster(unit, cluster);
    }

    private void UpdateClusterPosition(Unit unit, VisualElement cluster)
    {
        Camera cam = Camera.main;
        if (cam == null)
            return;

        Vector3 panelPos = RuntimePanelUtils.CameraTransformWorldToPanel(
            root.panel,
            unit.transform.position,
            cam
        );

        cluster.style.translate = new Translate(
            panelPos.x + clusterOffset.x,
            panelPos.y + clusterOffset.y,
            0
        );
    }

    private void PopulateCluster(Unit unit, VisualElement cluster)
    {
        IReadOnlyList<ActiveEffect> effects = unit.ActiveEffects;
        int total = effects.Count;
        
        Image icon0 = cluster.Q<Image>("StatusIcon0");
        Image icon1 = cluster.Q<Image>("StatusIcon1");
        Image icon2 = cluster.Q<Image>("StatusIcon2");

        List<Image> icons = new() { icon0, icon1, icon2 };

        for (int i = 0; i < icons.Count; i++)
        {
            if (icons[i] == null) continue;

            if (i >= total)
            {
                icons[i].style.display = DisplayStyle.None;
                continue;
            }

            ActiveEffect effect = effects[i];
            icons[i].style.display = DisplayStyle.Flex;
            icons[i].image = effect.ability.icon;

            ApplyClusterIconStyling(icons[i], effect);
        }
        
        if (total == 1 && icon0 != null)
        {
            icon0.RemoveFromClassList("icon-a");
            icon0.RemoveFromClassList("icon-b");
            icon0.RemoveFromClassList("icon-c");
            icon0.AddToClassList("icon-single");
        }
        else
        {
            RestoreDefaultIconClasses(icon0, icon1, icon2);
        }
    }

    private void RestoreDefaultIconClasses(Image icon0, Image icon1, Image icon2)
    {
        if (icon0 != null)
        {
            icon0.RemoveFromClassList("icon-single");
            if (!icon0.ClassListContains("icon-a")) icon0.AddToClassList("icon-a");
        }

        if (icon1 != null)
        {
            icon1.RemoveFromClassList("icon-single");
            if (!icon1.ClassListContains("icon-b")) icon1.AddToClassList("icon-b");
        }

        if (icon2 != null)
        {
            icon2.RemoveFromClassList("icon-single");
            if (!icon2.ClassListContains("icon-c")) icon2.AddToClassList("icon-c");
        }
    }

    private void ApplyIconTint(Image image, ActiveEffect effect)
    {
        if (image == null || effect.ability == null)
            return;

        if (effect.ability.damagePerTurn > 0)
        {
            image.style.unityBackgroundImageTintColor = new StyleColor(new Color(1f, 0.65f, 0.35f));
        }
        else if (effect.ability.isBuff)
        {
            image.style.unityBackgroundImageTintColor = new StyleColor(new Color(0.45f, 0.8f, 1f));
        }
        else
        {
            image.style.unityBackgroundImageTintColor = new StyleColor(Color.white);
        }
    }

    private void OnClusterEnter(PointerEnterEvent evt)
    {
        if (evt.currentTarget is not VisualElement cluster)
            return;

        if (cluster.userData is not Unit unit || unit == null)
            return;

        ShowStatusPanel(unit);
        MoveStatusPanel(evt.position);
    }

    private void OnClusterMove(PointerMoveEvent evt)
    {
        if (statusPanel.style.display == DisplayStyle.Flex)
            MoveStatusPanel(evt.position);
    }

    private void OnClusterLeave(PointerLeaveEvent evt)
    {
        HideStatusPanel();
    }

    private void ShowStatusPanel(Unit unit)
    {
        if (unit == null) return;

        statusCardList.Clear();

        var groupedEffects = unit.ActiveEffects
            .GroupBy(effect => effect.ability);

        foreach (var group in groupedEffects)
        {
            ActiveEffect representative = group.First();
            int stacks = group.Count();

            VisualElement card = CreateStatusCard(representative, stacks);
            statusCardList.Add(card);
        }

        statusPanel.style.display = DisplayStyle.Flex;
        statusPanel.BringToFront();
    }

    private void MoveStatusPanel(Vector2 pointerPosition)
    {
        statusPanel.style.left = pointerPosition.x + panelOffset.x;
        statusPanel.style.top = pointerPosition.y + panelOffset.y;
    }

    private void HideStatusPanel()
    {
        statusPanel.style.display = DisplayStyle.None;
    }

    private VisualElement CreateStatusCard(ActiveEffect effect, int stacks)
    {
        VisualElement card = new VisualElement();
        card.AddToClassList("status-card");

        VisualElement header = new VisualElement();
        header.AddToClassList("status-card-header");

        Image icon = new Image();
        icon.AddToClassList("status-card-icon");
        icon.image = effect.ability != null ? effect.ability.icon : null;
        ApplyCardIconTint(icon, effect);

        Label name = new Label(effect.ability != null ? effect.ability.abilityName : "Effect");
        name.AddToClassList("status-card-name");

        string turnText = stacks > 1
            ? $"{effect.turnsRemaining}T  x{stacks}"
            : $"{effect.turnsRemaining}T";

        Label turns = new Label(turnText);
        turns.AddToClassList("status-card-turns");

        header.Add(icon);
        header.Add(name);
        header.Add(turns);

        Label description = new Label(BuildCardDescription(effect));
        description.AddToClassList("status-card-description");

        card.Add(header);
        card.Add(description);

        return card;
    }

    private void ApplyCardIconTint(Image image, ActiveEffect effect)
    {
        if (image == null || effect.ability == null)
            return;

        if (effect.ability.damagePerTurn > 0)
            image.style.unityBackgroundImageTintColor = new StyleColor(new Color(0.85f, 0.55f, 0.30f));
        else if (effect.ability.isBuff)
            image.style.unityBackgroundImageTintColor = new StyleColor(new Color(0.35f, 0.70f, 0.95f));
        else
            image.style.unityBackgroundImageTintColor = new StyleColor(new Color(0.70f, 0.55f, 0.75f));
    }

    private string BuildCardDescription(ActiveEffect effect)
    {
        UnitAbility ability = effect.ability;
        if (ability == null) return "Active effect";

        List<string> parts = new();

        if (!string.IsNullOrWhiteSpace(ability.description))
            parts.Add(ability.description);

        /*
        if (ability.damagePerTurn != 0)
            parts.Add($"Damage/turn: {ability.damagePerTurn}");

        if (ability.agiModifier != 0)
            parts.Add($"AGI {(ability.agiModifier > 0 ? "+" : "")}{ability.agiModifier}");

        if (ability.strModifier != 0)
            parts.Add($"STR {(ability.strModifier > 0 ? "+" : "")}{ability.strModifier}");

        if (ability.endModifier != 0)
            parts.Add($"END {(ability.endModifier > 0 ? "+" : "")}{ability.endModifier}");

        if (ability.intModifier != 0)
            parts.Add($"INT {(ability.intModifier > 0 ? "+" : "")}{ability.intModifier}");

        if (ability.dexModifier != 0)
            parts.Add($"DEX {(ability.dexModifier > 0 ? "+" : "")}{ability.dexModifier}");

        if (ability.actionModifier != 0)
            parts.Add($"Actions {(ability.actionModifier > 0 ? "+" : "")}{ability.actionModifier}");

        if (ability.isStackable)
            parts.Add("Stackable");
        */
        
        return string.Join("\n", parts);
    }

    private void OnDisable()
    {
        if (statusPanel != null)
            statusPanel.style.display = DisplayStyle.None;
    }
    
    private void ApplyClusterIconStyling(Image image, ActiveEffect effect)
    {
        if (image == null || effect.ability == null)
            return;

        image.RemoveFromClassList("status-icon-buff");
        image.RemoveFromClassList("status-icon-dot");
        image.RemoveFromClassList("status-icon-debuff");

        image.image = effect.ability.icon;
        image.style.unityBackgroundImageTintColor = new StyleColor(new Color(0.95f, 0.95f, 0.95f, 1f));

        bool isDot = effect.ability.damagePerTurn > 0;
        bool isBuff = effect.ability.isBuff;
        bool isDebuff = !isBuff && (
            isDot ||
            effect.ability.strModifier < 0 ||
            effect.ability.endModifier < 0 ||
            effect.ability.intModifier < 0 ||
            effect.ability.agiModifier < 0 ||
            effect.ability.dexModifier < 0 ||
            effect.ability.actionModifier < 0
        );

        if (isDot)
            image.AddToClassList("status-icon-dot");
        else if (isBuff)
            image.AddToClassList("status-icon-buff");
        else if (isDebuff)
            image.AddToClassList("status-icon-debuff");
    }
}