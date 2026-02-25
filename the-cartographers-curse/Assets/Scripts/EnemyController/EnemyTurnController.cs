using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;

public class EnemyTurnController : MonoBehaviour
{
    [SerializeField] private TurnController turnController;
    [SerializeField] private GameObject enemyList;
    [SerializeField] private MoveRangeOverlay moveOverlay;
    [SerializeField] private GridOccupancy occupancy;
    [SerializeField] private Tilemap groundMap;
    private Coroutine enemyRoutine;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach(Transform enemy in enemyList.transform)
        {
            Debug.Log("Enemy Name: " + enemy.name);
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
                Debug.Log(enemy.name + " pos: " + groundMap.WorldToCell(enemy.position));
                moveOverlay.FindPath(groundMap.WorldToCell(enemy.position), enemy.GetComponent<Unit>().agi, occupancy.OccupiedCells);
                yield return new WaitForSeconds(1f);
                int randomPos = Random.Range(0, moveOverlay.MoveCells.Count);
                Debug.Log("New Position: " + moveOverlay.MoveCells.ElementAt(randomPos));
                enemy.GetComponent<Unit>().MoveTo(moveOverlay.MoveCells.ElementAt(randomPos));
                occupancy.Rebuild();
                yield return new WaitForSeconds(1f);   
            }
        }
        yield return new WaitForSeconds(1f);
        Debug.Log("Switching back to player turn");
        moveOverlay.HideTiles();
        turnController.turn = Turn.Player;
        enemyRoutine = null;
    }

}
