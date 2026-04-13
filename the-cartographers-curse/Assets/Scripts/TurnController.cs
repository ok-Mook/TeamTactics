using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public enum Turn
{
	Player,
	Enemy,
	Lobby,
	Tutorial
}

public class TurnController : MonoBehaviour
{
	private InputAction closeGame;
	[SerializeField] public Turn turn = Turn.Player;
	[SerializeField] public GameObject spawnPoints = null;
	[SerializeField] private GameObject playerList;
	[SerializeField] private GameObject tutorialList;
	[SerializeField] private GameObject enemyList;
	private int enemyCount = 0;
	public bool allEnemiesDead = false;
	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
	{
		closeGame = InputSystem.actions.FindAction("CloseGame");
		// only case this doesn't happen is if the turn is manually set to a different one. Say, in the lobby
		if(turn == Turn.Player)
		{
			// TODO: Initialize player spawns and turns
			playerList = GameObject.Find("PlayerList");
			int ctr = 0;
			foreach(Transform player in playerList.transform)
			{
				var playerUnit = player.GetComponent<Unit>();
				playerUnit.hasMoved = false;
				playerUnit.actionsRemaining = playerUnit.currentMaxActions;
				playerUnit.hasMoved = false;
				playerUnit.hasWaited = false;
				playerUnit.AssignGroundMap();
				player.position = spawnPoints.transform.GetChild(ctr).position;
				ctr++;
			}
			Destroy(spawnPoints);
		}

		if(turn == Turn.Tutorial)
		{
			tutorialList = GameObject.Find("Tutorial List");
			int ctr = 0;
			foreach(Transform player in tutorialList.transform)
			{
				var playerUnit = player.GetComponent<Unit>();
				playerUnit.hasMoved = false;
				playerUnit.actionsRemaining = playerUnit.currentMaxActions;
				playerUnit.hasMoved = false;
				playerUnit.hasWaited = false;
				playerUnit.AssignGroundMap();
				player.position = spawnPoints.transform.GetChild(ctr).position;
				ctr++;
			}
			Destroy(spawnPoints);
		}
        
	}

	// Update is called once per frame
	void Update()
	{
		enemyCount = 0;
        if(closeGame.WasPressedThisFrame())
		{
			Application.Quit();
		}

		if(turn == Turn.Enemy)
		{
			foreach(Transform enemy in enemyList.transform)
		{
			if(enemy.GetComponent<Unit>().IsAlive)
			{
				enemyCount += 1;
			}
		}
		}
		
		if (enemyCount == 0)
		{
			allEnemiesDead = true;
		} else
		{
			allEnemiesDead = false;
		}
	}

    [System.Obsolete]
    public void ProcessTeamStatusEffects(Team team)
	{
		var allUnits = FindObjectsOfType<Unit>();
		foreach (var unit in allUnits)
		{
			if (unit == null) continue;
			if (!unit.IsAlive) continue;
			if (unit.Team != team) continue;

			unit.ProcessStatusEffects();
		}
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
