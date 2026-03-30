using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.InputSystem;

public class LobbyController : MonoBehaviour
{
    private InputAction interact;
    [SerializeField] private GameObject player;
    [SerializeField] private Tilemap ground;
    [SerializeField] private MouseWorld mouseWorld;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void Awake()
	{
		interact = InputSystem.actions.FindAction("Interact");
    }

    // Update is called once per frame
    void Update()
    {
        if (interact == null || !interact.WasPressedThisFrame()) return;
        Vector3 worldClick = mouseWorld.GetMouseWorldOnTilemapPlane();
		Vector3Int targetCell = ground.WorldToCell(worldClick);
        
        if(ground.HasTile(targetCell))
        {
            player.GetComponent<Unit>().MoveTo(targetCell);
        }
    }
}
