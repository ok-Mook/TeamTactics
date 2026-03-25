using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;

public class EnemyTurnController : MonoBehaviour
{
    private static WaitForSeconds _waitForSeconds1 = new WaitForSeconds(1f);
    [SerializeField] private TurnController turnController;
    [SerializeField] private GameObject enemyList;
    [SerializeField] private MoveRangeOverlay moveOverlay;
    [SerializeField] private GridOccupancy occupancy;
    [SerializeField] private Tilemap groundMap;
    [SerializeField] private HealthUIController healthUI;
    private Coroutine enemyRoutine;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach(Transform enemy in enemyList.transform)
        {
            //Debug.Log("Enemy Name: " + enemy.name);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(turnController.turn == Turn.Enemy)
        {
            enemyRoutine ??= StartCoroutine(enemyTurn());
        }
    }

    IEnumerator enemyTurn()
    {
        Debug.Log("Now enemy turn");
        foreach(Transform enemy in enemyList.transform)
        {
            if(enemy.GetComponent<Unit>().IsAlive)
            {
                occupancy.Rebuild();
                // Draw UI Elements
                Debug.Log(enemy.name + " pos: " + groundMap.WorldToCell(enemy.position));
                moveOverlay.FindPath(groundMap.WorldToCell(enemy.position), 0, enemy.GetComponent<Unit>().agi, occupancy.OccupiedCells, null);
                healthUI.SetEnemyHP(enemy.GetComponent<Unit>());

                Debug.Log("Units in range of enemy: ");
                foreach(var u in moveOverlay.inRangeUnits)
                {
                   Debug.Log(u.Team + ", " + u.gameObject.transform.position);
                }

                // Calculate movement position
                yield return _waitForSeconds1;
                int randomPos = Random.Range(0, moveOverlay.MoveCells.Count);

                // Move to it and refresh occupancy
                Debug.Log("New Position: " + moveOverlay.MoveCells.ElementAt(randomPos));
                enemy.GetComponent<Unit>().MoveTo(moveOverlay.MoveCells.ElementAt(randomPos));
                occupancy.Rebuild();

                // Wait and hide UI
                yield return _waitForSeconds1;
                healthUI.HideEnemyUI();   
            }
        }
        yield return new WaitForSeconds(1f);
        Debug.Log("Switching back to player turn");
        moveOverlay.HideTiles();
        turnController.turn = Turn.Player;
        enemyRoutine = null;
    }

}
