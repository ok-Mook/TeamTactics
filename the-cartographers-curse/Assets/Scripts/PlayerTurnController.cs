using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;
using System.Linq;

public class PlayerTurnController : MonoBehaviour
{
    private InputAction interact;

    [Header("Refs")]
    [SerializeField] private MouseWorld mouseWorld;
    [SerializeField] private UnitSelector selector;
    [SerializeField] private MoveRangeOverlay moveOverlay;
    [SerializeField] private GridActionResolver actionResolver;
    [SerializeField] private Tilemap groundMap;
    [SerializeField] private Tilemap wallMap;

    [Header("Tuning")]
    [SerializeField] private int movementRange = 3;

    private bool playerTurn = true;
    private bool hasSelection = false;
    private GameObject selectedObj;

    private void Start()
    {
        interact = InputSystem.actions.FindAction("Interact");
        moveOverlay.Clear();
    }

    private void Update()
    {
        if (!playerTurn) return;
        if (!interact.WasPressedThisFrame()) return;

        Vector3 worldClick = mouseWorld.GetMouseWorldOnZ0();

        if (!hasSelection)
        {
            selectedObj = selector.TrySelectPlayerUnit(worldClick);
            if (selectedObj == null) return;

            Vector3Int startCell = groundMap.WorldToCell(selectedObj.transform.position);
            moveOverlay.Show(startCell, movementRange);
            hasSelection = true;
            return;
        }

        // movement/attack
        Vector3Int targetCell = groundMap.WorldToCell(worldClick);

        // must be in range
        if (!moveOverlay.ReachableTiles.Contains(targetCell))
        {
            Debug.Log("Tile Out Of Range");
            return;
        }

        bool acted = actionResolver.TryResolveMoveOrAttack(selectedObj, targetCell);
        if (!acted) return;

        // end selection + turn
        moveOverlay.Clear();
        hasSelection = false;
        selectedObj = null;

        playerTurn = false;
        StartCoroutine(EnemyTurnCoroutine());
    }

    private IEnumerator EnemyTurnCoroutine()
    {
        yield return new WaitForSeconds(0.25f);
        playerTurn = true;
    }
}
