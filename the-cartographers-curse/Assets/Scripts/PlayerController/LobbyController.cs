using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;
using PrimeTween;

public class LobbyController : MonoBehaviour
{
    private InputAction interact;
    private InputAction openmenu;
    [SerializeField] private GameObject player;
    [SerializeField] private Tilemap ground;
    [SerializeField] private MouseWorld mouseWorld;
    [SerializeField] private GridActionResolver resolver;
    [SerializeField] private MoveRangeOverlay overlay; // necessary to make TryMove not kill me
    [SerializeField] private SelectorUIScript SelectorUI;
    [SerializeField] private PlayerListScript PlayerList;
    [SerializeField] private UnityEngine.UI.Image fade;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SelectorUI.HideUI();
        PlayerList = GameObject.Find("PlayerList").GetComponent<PlayerListScript>();
    }

    void Awake()
	{
		interact = InputSystem.actions.FindAction("Interact");
        openmenu = InputSystem.actions.FindAction("Crouch");
    }

    // Update is called once per frame
    void Update()
    {
        if(openmenu.WasPressedThisFrame())
        {
            SelectorUI.ShowUI();
        }
        if (interact == null || !interact.WasPressedThisFrame() || SelectorUI.isOpen) return;
        Vector3 worldClick = mouseWorld.GetMouseWorldOnTilemapPlane();
		Vector3Int targetCell = ground.WorldToCell(worldClick);
        
        if(player.GetComponent<Unit>().playingAnim)
        {
            return;
        }

        if(ground.HasTile(targetCell))
        {
            resolver.TryMove(player.GetComponent<Unit>(), targetCell, overlay, true);
            if(resolver.unitMenu)
            {
                SelectorUI.ShowUI();
                resolver.unitMenu = false;
            }

            if(resolver.lobbyStaircase)
            {
                // Main Unit
                PlayerList.CreateNewUnit(4);
                foreach(var unit in SelectorUI.units)
                {
                    PlayerList.CreateNewUnit(unit.index);
                }
                fade.gameObject.SetActive(true);
                Tween.Alpha(fade, endValue: 1, 0.5f).OnComplete(() => SceneManager.LoadScene(Random.Range(2, 5)));
            }
        }
    }
}
