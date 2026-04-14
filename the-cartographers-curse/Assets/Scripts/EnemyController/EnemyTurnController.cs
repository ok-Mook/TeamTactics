using System.Collections;
using System.Collections.Generic;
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
        playerList = GameObject.Find("PlayerList");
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

            if (!enemyUnit.IsAlive) continue;

            occupancy.Rebuild();

            // Get enemy position
            Vector3Int enemyPos = groundMap.WorldToCell(enemyUnit.transform.position);
            if (enemyUnit.Abilities == null || enemyUnit.Abilities.Count == 0) continue;
            UnitAbility ability = enemyUnit.Abilities[0];
            
            // Find nearest player using path distance
            Unit nearestUnit = null;
            int bestDistance = int.MaxValue;

            foreach (Transform player in playerList.transform)
            {
                Unit playerUnit = player.GetComponent<Unit>();
                if (!playerUnit.IsAlive) continue;

                Vector3Int pPos = groundMap.WorldToCell(player.position);
                int distToEnemy = Mathf.Abs(enemyPos.x - pPos.x) + Mathf.Abs(enemyPos.y - pPos.y);

                if (distToEnemy < bestDistance)
                {
                    bestDistance = distToEnemy;
                    nearestUnit = playerUnit;
                }
            }
            
            // Draw UI Elements
            moveOverlay.FindPath( enemyPos, 0, enemyUnit.AGI, occupancy.OccupiedCells, null );
            healthUI.SetEnemyHP(enemyUnit);

            bool playerInRange = false;
            HashSet<Unit> playersInRange = new();

            // Check if any player is attackable THIS TURN
            foreach (Transform player in playerList.transform)
            {
                Unit playerUnit = player.GetComponent<Unit>();
                if (!playerUnit.IsAlive) continue;

                Vector3Int pPos = groundMap.WorldToCell(player.position);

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
            
            // Target Selection
            Unit bestTarget = null;
            int bestScore = int.MinValue;

            foreach (var u in playersInRange)
            {
                if (!u.IsAlive) continue;

                int score = 0;

                if (u.currentHP <= ability.damage)
                    score += 100;

                score += (100 - u.currentHP);

                if (score > bestScore)
                {
                    bestScore = score;
                    bestTarget = u;
                }
            }

            Unit target = playerInRange ? bestTarget : nearestUnit;

            if (target == null)
            {
                Debug.Log("No valid target found.");
                yield return _waitForSeconds1;
                healthUI.HideEnemyUI();
                continue;
            }

            Vector3Int targetPos = groundMap.WorldToCell(target.transform.position);

            // Default: stay in place
            Vector3Int bestMove = enemyPos;
            
            // If no player in range -> wander

            if (!playerInRange)
            {
                int engageDistance = 8;

                // Wander if far away
                if (bestDistance > engageDistance)
                {
                    List<Vector3Int> candidates = new();

                    foreach (var cell in moveOverlay.MoveCells)
                    {
                        if (cell != enemyPos && occupancy.OccupiedCells.Contains(cell)) continue;
                        if (cell == enemyPos) continue;

                        candidates.Add(cell);
                    }

                    if (candidates.Count > 0)
                    {
                        bestMove = candidates[Random.Range(0, candidates.Count)];
                    }
                }
                else
                {
                    // Close enough to care -> move toward nearest unit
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
                }

                yield return _waitForSeconds1;

                if (bestMove != enemyPos)
                {
                    Debug.Log("Enemy moving: " + bestMove);
                    List<Vector3Int> path = moveOverlay.GetPath(enemyPos, bestMove);
                    if (path.Count > 0)
                    {
                        yield return StartCoroutine(enemyUnit.MoveAlongPath(path));
                        occupancy.Rebuild();
                    }
                }
            }
            else // ATTACK >:(
            {
                
                int bestDist = int.MaxValue;

                foreach (var cell in moveOverlay.MoveCells)
                {
                    if (cell != enemyPos && occupancy.OccupiedCells.Contains(cell)) continue;

                    int dist = Mathf.Abs(cell.x - targetPos.x) + Mathf.Abs(cell.y - targetPos.y);

                    if (dist >= ability.minRange && dist <= ability.maxRange)
                    {
                        bestMove = cell;
                        break;
                    }

                    if (dist < bestDist)
                    {
                        bestDist = dist;
                        bestMove = cell;
                    }
                }

                yield return _waitForSeconds1;

                if (bestMove != enemyPos)
                {
                    Debug.Log("Enemy moving to attack: " + bestMove);
                    List<Vector3Int> path = moveOverlay.GetPath(enemyPos, bestMove);
                    yield return StartCoroutine(enemyUnit.MoveAlongPath(path));
                }

                occupancy.Rebuild();

                Vector3Int finalPos = groundMap.WorldToCell(enemyUnit.transform.position);
                int finalDist = Mathf.Abs(finalPos.x - targetPos.x) + Mathf.Abs(finalPos.y - targetPos.y);

                if (finalDist >= ability.minRange && finalDist <= ability.maxRange)
                {
                    Debug.Log("Enemy attacking target at: " + targetPos);
                    actionResolver.TryAttack(enemyUnit, ability, targetPos);
                }
            }

            occupancy.Rebuild();
            yield return _waitForSeconds1;
            healthUI.HideEnemyUI();
        }

        yield return new WaitForSeconds(1f);

        Debug.Log("Switching back to player turn");
        moveOverlay.HideTiles();
        turnController.turn = Turn.Player;
        turnController.ProcessTeamStatusEffects(Team.Player);
        enemyRoutine = null;
    }
    
}
