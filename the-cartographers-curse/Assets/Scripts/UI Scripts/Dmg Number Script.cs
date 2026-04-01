using UnityEngine;
using UnityEngine.UIElements;
using PrimeTween;


public class DmgNumberScript : MonoBehaviour
{
    [SerializeField] private UIDocument dmgUI;
    private VisualElement root;
    private Label dmgNumber;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        Debug.Log(dmgUI);
        root = dmgUI.rootVisualElement;
        dmgNumber = root.Q<Label>("DmgNumber");
        dmgNumber.style.position = Position.Absolute;
        dmgNumber.style.display = DisplayStyle.None;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void DisplayDamageNum(Transform unit, int damage)
    {
        dmgNumber.style.display = DisplayStyle.Flex;
        Camera cam = Camera.main;
        Vector3 viewPos = RuntimePanelUtils.CameraTransformWorldToPanel(root.panel, unit.position, cam);
        dmgNumber.text = "-" + damage;
        dmgNumber.style.translate = new Translate(viewPos.x, viewPos.y - 20, 0);
        Tween.Position(dmgNumber.transform, dmgNumber.transform.position + new Vector3(0,-20,0), 0.3f);
        Debug.Log(viewPos);
        Invoke(nameof(HideNum), 0.4f);
    }

    private void HideNum()
    {
        dmgNumber.style.display = DisplayStyle.None;
    }
}
