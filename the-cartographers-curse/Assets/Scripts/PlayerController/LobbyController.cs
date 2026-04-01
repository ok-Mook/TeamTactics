using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;
using Unity.AppUI.Redux;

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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SelectorUI.HideUI();
    }

    void Awake()
	{
		interact = InputSystem.actions.FindAction("Interact");
        openmenu = InputSystem.actions.FindAction("OpenMenuTest");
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
        
        if(ground.HasTile(targetCell))
        {
            resolver.TryMove(player.GetComponent<Unit>(), targetCell, overlay, true);
            if(resolver.lobbyStaircase)
            {
                // Main Unit
                PlayerList.CreateNewUnit(4);
                foreach(var unit in SelectorUI.units)
                {
                    PlayerList.CreateNewUnit(unit.index);
                }
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
            }
        }
    }
}
