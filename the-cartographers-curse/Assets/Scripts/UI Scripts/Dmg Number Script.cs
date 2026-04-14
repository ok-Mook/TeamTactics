using Combat;
using UnityEngine;
using UnityEngine.UIElements;
using PrimeTween;


public class DmgNumberScript : MonoBehaviour
{
    [SerializeField] private UIDocument dmgUI;
    private VisualElement root;
    private Label dmgNumber;
    private Label expNumber;
    private ProgressBar healthBar;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        Debug.Log(dmgUI);
        root = dmgUI.rootVisualElement;
        dmgNumber = root.Q<Label>("DmgNumber");
        dmgNumber.style.display = DisplayStyle.None;

        expNumber = root.Q<Label>("ExpNumber");
        expNumber.style.display = DisplayStyle.None;

        healthBar = root.Q<ProgressBar>("HealthBar");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ResolveHealthBar(Unit unit, Transform tform)
    {
        healthBar.style.display = DisplayStyle.Flex;
        healthBar.lowValue = 0;
        healthBar.highValue = unit.maxHP;
        healthBar.value = unit.currentHP;
        healthBar.title = unit.currentHP + "/" + unit.maxHP;

        Camera cam = Camera.main;
        Vector3 viewPos = RuntimePanelUtils.CameraTransformWorldToPanel(root.panel, tform.position, cam);
        healthBar.style.translate = new Translate(viewPos.x - 30, viewPos.y, 0);
    }

    public void HideHealthBar() {
        healthBar.style.display = DisplayStyle.None;
    }

    public void DisplayDamageNum(Transform unit, int damage, float multiplier, DamageType damageType)
    {
        dmgNumber.style.display = DisplayStyle.Flex;
        Unit unitt = unit.GetComponent<Unit>();
        Camera cam = Camera.main;
        float time;
        Vector3 viewPos = RuntimePanelUtils.CameraTransformWorldToPanel(root.panel, unit.position, cam);
        if (unitt.Team == Team.Enemy) {
            if (multiplier == 0) { dmgNumber.text = $"Immune :("; time = 1f;} // Immune
            else if (multiplier > 0 && multiplier < 1) { dmgNumber.text = $"Resistant  - {damage}"; time = 1f;} // Resistant
            else {dmgNumber.text = "-" + damage; time = .5f;} // Normal
        }
        else
        {
            if (multiplier == 0) { dmgNumber.text = $"Immune :)"; time = 1f;} // Immune
            else if (multiplier > 0 && multiplier < 1) { dmgNumber.text = $"Resistant  - {damage}"; time = 1f;} // Resistant
            else {dmgNumber.text = "-" + damage; time = .5f;} // Normal
        }
        dmgNumber.style.translate = new Translate(viewPos.x, viewPos.y - 20, 0);
        Tween.Position(dmgNumber.transform, dmgNumber.transform.position + new Vector3(0,-20,0), 0.3f);
        Invoke(nameof(HideDmgNum), time);
    }

    public void DisplayExpNum(Transform unit, int exp)
    {
        expNumber.style.display = DisplayStyle.Flex;
        Camera cam = Camera.main;
        Vector3 viewPos = RuntimePanelUtils.CameraTransformWorldToPanel(root.panel, unit.position, cam);
        expNumber.text = "+" + exp + " exp";
        expNumber.style.translate = new Translate(viewPos.x, viewPos.y - 100, 0);
        Tween.Position(expNumber.transform, expNumber.transform.position + new Vector3(0,-20,0), 0.3f);
        Invoke(nameof(HideExpNum), 0.4f);
    }

    private void HideDmgNum()
    {
        dmgNumber.style.display = DisplayStyle.None;
    }

    private void HideExpNum()
    {
        expNumber.style.display = DisplayStyle.None;
    }
}
