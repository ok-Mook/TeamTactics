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
    [SerializeField] private GameObject playerList;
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

        foreach (Transform enemy in enemyList.transform)
        {
            Unit enemyUnit = enemy.GetComponent<Unit>();

            if (enemyUnit.IsAlive)
            {
                occupancy.Rebuild();

                // Draw UI Elements
                moveOverlay.FindPath(
                    groundMap.WorldToCell(enemy.position),
                    0,
                    enemyUnit.AGI,
                    occupancy.OccupiedCells,
                    null
                );
                healthUI.SetEnemyHP(enemyUnit);

                // Get enemy position
                Vector3Int enemyPos = groundMap.WorldToCell(enemyUnit.transform.position);
                UnitAbility ability = enemyUnit.Abilities[0];

                bool playerInRange = false;
                HashSet<Unit> playersInRange = new();

                // Find nearest player (used when no one is attackable this turn)
                Unit nearestUnit = null;
                int bestDistance = int.MaxValue;

                foreach (Transform player in playerList.transform)
                {
                    Unit playerUnit = player.GetComponent<Unit>();
                    if (!playerUnit.IsAlive) continue;

                    Vector3Int pPos = groundMap.WorldToCell(player.position);

                    // Track nearest living player
                    int distToEnemy = Mathf.Abs(enemyPos.x - pPos.x) + Mathf.Abs(enemyPos.y - pPos.y);
                    if (distToEnemy < bestDistance)
                    {
                        bestDistance = distToEnemy;
                        nearestUnit = playerUnit;
                    }

                    // Check if player can be attacked from any reachable move cell
                    foreach (var cell in moveOverlay.MoveCells)
                    {
                        if (cell != enemyPos && occupancy.OccupiedCells.Contains(cell)) continue;
                        int dist = Mathf.Abs(cell.x - pPos.x) + Mathf.Abs(cell.y - pPos.y);

                        if (dist >= ability.minRange && dist <= ability.maxRange)
                        {
                            playerInRange = true;
                            playersInRange.Add(playerUnit);
                            break;
                        }
                    }
                }

                // Choose the best target (prioritize kills, then lowest HP)
                Unit bestTarget = null;
                int bestScore = int.MinValue;

                foreach (var u in playersInRange)
                {
                    int score = 0;

                    if (!u.IsAlive) continue;

                    int damage = ability.damage;

                    // Prefer targets we can kill
                    if (u.currentHP <= damage)
                        score += 100;

                    // Prefer lower HP targets
                    score += (100 - u.currentHP);

                    if (score > bestScore)
                    {
                        bestScore = score;
                        bestTarget = u;
                    }
                }

                // Select target:
                // If someone is in range -> bestTarget
                // Otherwise -> nearestUnit
                Unit target = playerInRange ? bestTarget : nearestUnit;

                // Safety check (no players alive, etc.)
                if (target == null)
                {
                    Debug.Log("No valid target found.");
                    yield return _waitForSeconds1;
                    healthUI.HideEnemyUI();
                    continue;
                }

                Vector3Int targetPos = groundMap.WorldToCell(target.transform.position);

                // Default: stay in current position
                Vector3Int bestMove = enemyPos;

                // If no player in range -> move toward nearest player
                if (!playerInRange)
                {
                    int bestDist = int.MaxValue;

                    foreach (var cell in moveOverlay.MoveCells)
                    {
                        if (cell != enemyPos && occupancy.OccupiedCells.Contains(cell)) continue;
                        int dist = Mathf.Abs(cell.x - targetPos.x) + Mathf.Abs(cell.y - targetPos.y);

                        if (dist < bestDist)
                        {
                            bestDist = dist;
                            bestMove = cell;
                        }
                    }

                    yield return _waitForSeconds1;

                    // Move to best position
                    if (bestMove != enemyPos)
                    {
                        Debug.Log("Enemy moving toward player: " + bestMove);
                        List<Vector3Int> path = moveOverlay.GetPath(enemyPos, bestMove);
                        yield return StartCoroutine(enemyUnit.MoveAlongPath(path));
                    }
                }
                else
                {
                    // Player in range -> attempt to move into attack position
                    bool foundInRange = false;
                    int bestDist = int.MaxValue;

                    foreach (var cell in moveOverlay.MoveCells)
                    {
                        if (cell != enemyPos && occupancy.OccupiedCells.Contains(cell)) continue;
                        
                        int dist = Mathf.Abs(cell.x - targetPos.x) + Mathf.Abs(cell.y - targetPos.y);

                        // Ideal attack position
                        if (dist >= ability.minRange && dist <= ability.maxRange)
                        {
                            bestMove = cell;
                            foundInRange = true;
                            break;
                        }

                        // Otherwise move as close as possible
                        if (dist < bestDist)
                        {
                            bestDist = dist;
                            bestMove = cell;
                        }
                    }

                    yield return _waitForSeconds1;

                    // Move to attack position
                    if (bestMove != enemyPos)
                    {
                        Debug.Log("Enemy moving to attack position: " + bestMove);
                        List<Vector3Int> path = moveOverlay.GetPath(enemyPos, bestMove);
                        yield return StartCoroutine(enemyUnit.MoveAlongPath(path));
                    }

                    occupancy.Rebuild();

                    // Recalculate position after movement
                    Vector3Int finalPos = groundMap.WorldToCell(enemyUnit.transform.position);
                    int finalDist = Mathf.Abs(finalPos.x - targetPos.x) + Mathf.Abs(finalPos.y - targetPos.y);

                    // Attack if target is within ability range after moving
                    if (finalDist >= ability.minRange && finalDist <= ability.maxRange)
                    {
                        Debug.Log("Enemy attacking target at: " + targetPos);
                        actionResolver.TryAttack(enemyUnit, ability, targetPos);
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
    
}
