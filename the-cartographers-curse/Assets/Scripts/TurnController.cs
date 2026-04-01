using UnityEngine;
using System.Collections;

public enum Turn
{
    Player,
    Enemy
}

public class TurnController : MonoBehaviour
{
    [SerializeField] public Turn turn = Turn.Player;
    [SerializeField] public GameObject spawnPoints;
    private GameObject playerList;
    private GameObject enemyList;

    private bool enemyTurnRunning = false;

    void Start()
    {
        playerList = GameObject.Find("PlayerList");
        enemyList = GameObject.Find("EnemyList");

        int ctr = 0;
        foreach (Transform player in playerList.transform)
        {
            var playerUnit = player.GetComponent<Unit>();
            playerUnit.hasMoved = false;
            playerUnit.hasActed = false;
            playerUnit.hasWaited = false;
            playerUnit.AssignGroundMap();

            if (spawnPoints != null && ctr < spawnPoints.transform.childCount)
            {
                player.position = spawnPoints.transform.GetChild(ctr).position;
            }

            ctr++;
        }

        if (spawnPoints != null)
            Destroy(spawnPoints);
    }

    void Update()
    {
        if (turn == Turn.Enemy && !enemyTurnRunning)
        {
            StartCoroutine(EnemyTurnRoutine());
        }
    }

    private IEnumerator EnemyTurnRoutine()
    {
        enemyTurnRunning = true;

        Debug.Log("Enemy turn started");

        if (enemyList != null)
        {
            foreach (Transform enemy in enemyList.transform)
            {
                Unit enemyUnit = enemy.GetComponent<Unit>();
                if (enemyUnit == null || !enemyUnit.IsAlive)
                    continue;

                // TEMP: just mark enemy as having taken its turn
                enemyUnit.hasMoved = true;
                enemyUnit.hasActed = true;
                enemyUnit.hasWaited = true;

                Debug.Log($"{enemyUnit.name} enemy turn complete");

                yield return new WaitForSeconds(0.3f);
            }
        }

        ResetPlayerUnits();
        turn = Turn.Player;

        Debug.Log("Player turn started");

        enemyTurnRunning = false;
    }

    private void ResetPlayerUnits()
    {
        if (playerList == null) return;

        foreach (Transform player in playerList.transform)
        {
            Unit unit = player.GetComponent<Unit>();
            if (unit == null || !unit.IsAlive)
                continue;

            unit.hasMoved = false;
            unit.hasActed = false;
            unit.hasWaited = false;
        }
    }
}
