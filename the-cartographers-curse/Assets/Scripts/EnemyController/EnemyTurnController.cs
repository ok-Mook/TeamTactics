using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using UnityEngine;
using UnityEngine.Tilemaps;

public class EnemyTurnController : MonoBehaviour
{
    private static WaitForSeconds _waitForSeconds1 = new WaitForSeconds(1f);
    [SerializeField] private TurnController turnController;
    [SerializeField] private GameObject enemyList;
    [SerializeField] private MoveRangeOverlay moveOverlay;
    [SerializeField] private GridOccupancy occupancy;
    [SerializeField] private GridActionResolver actionResolver;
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
                //Debug.Log(enemy.name + " pos: " + groundMap.WorldToCell(enemy.position));
                moveOverlay.FindPath(groundMap.WorldToCell(enemy.position), 0, enemy.GetComponent<Unit>().AGI, occupancy.OccupiedCells, null);
                healthUI.SetEnemyHP(enemy.GetComponent<Unit>());

                bool playerInRange = false;
                Vector3Int playerPos = new(0, 0, 0);
                HashSet<Unit> playersInRange = new();

                Debug.Log("Units in range of enemy: ");
                foreach(var u in moveOverlay.inRangeUnits)
                {
                   Debug.Log(u.Team + ", " + groundMap.WorldToCell(u.gameObject.transform.position));
                   // check for player
                   if (u.IsAlive && u.Team == Team.Player)
                    {
                        // for simplicity's sake, we're just gonna use whatever player's here, I'll test this with multiple later
                        playerInRange = true;
                        playersInRange.Add(u);
                        // playerPos = groundMap.WorldToCell(u.gameObject.transform.position);
                    }
                }

                // If no player in range, then enemy moves to a random position
                // If player in range, things get a little scary
                if(!playerInRange)
                {
                    // Calculate movement position
                    yield return _waitForSeconds1;
                    int randomPos = Random.Range(0, moveOverlay.MoveCells.Count);

                    // Move to it and refresh occupancy
                    //Debug.Log("New Position: " + moveOverlay.MoveCells.ElementAt(randomPos));
                    enemy.GetComponent<Unit>().MoveTo(moveOverlay.MoveCells.ElementAt(randomPos));   
                } else
                {
                    // find the unit with the lowest health in the enemy range, and target them
                    int lowestHealth = int.MaxValue;
                    Unit lowestHealthUnit = null;
                    foreach(var u in playersInRange)
                    {
                        if(u.currentHP < lowestHealth)
                        {
                            lowestHealthUnit = u;
                            lowestHealth = u.currentHP;
                        }
                    }
                    
                    // Calculate movement position
                    playerPos = groundMap.WorldToCell(lowestHealthUnit.gameObject.transform.position);
                    yield return _waitForSeconds1;
                    Vector3Int posModifier = FindNearestFreeTile(playerPos);
                    Vector3Int zero = new(0,0,0);
                    if (posModifier != zero)
                    {
                        var newPos = playerPos + posModifier;
                        Debug.Log("New Position: " + newPos);
                        enemy.GetComponent<Unit>().MoveTo(newPos);

                        yield return new WaitForSeconds(0.7f);
                        // Attack logic (uhhhh probably will work I think I hope)
                        actionResolver.TryAttack(enemy.GetComponent<Unit>(), enemy.GetComponent<Unit>().Abilities[0], playerPos);
                    }
                }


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
        turnController.ProcessTeamStatusEffects(Team.Player);
        enemyRoutine = null;
    }
    
    private Vector3Int FindNearestFreeTile(Vector3Int targetTile)
    {
        // check above
        Debug.Log(targetTile);
        Vector3Int up = new(0,1,0);
        if(moveOverlay.InRangeCells.Contains<Vector3Int>(up + targetTile))
        {
            return up;
        }
        // then right of
        Debug.Log(targetTile);
        Vector3Int right = new(1,0,0);
        if(moveOverlay.InRangeCells.Contains<Vector3Int>(right + targetTile))
        {
            return right;
        }
        // then below
        Debug.Log(targetTile);
        Vector3Int below = new(0,-1,0);
        if(moveOverlay.InRangeCells.Contains<Vector3Int>(below + targetTile))
        {
            return below;
        }
        // then left of
        Debug.Log(targetTile);
        Vector3Int left = new(-1,0,0);
        if(moveOverlay.InRangeCells.Contains<Vector3Int>(left + targetTile))
        {
            return left;
        }
        return new(0,0,0);
    }
}
