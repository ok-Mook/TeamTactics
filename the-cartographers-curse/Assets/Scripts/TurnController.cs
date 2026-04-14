using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using Unity.VectorGraphics;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;
using System.Linq;
using System;
using System.Collections.Generic;
using PrimeTween;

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
	private InputAction lobby;
	[SerializeField] public Turn turn = Turn.Player;
	[SerializeField] public GameObject spawnPoints = null;
	[SerializeField] private GameObject playerList;
	[SerializeField] private GameObject tutorialList;
	[SerializeField] private EnemyListScript enemyList;
	[SerializeField] private GameObject enemySpawnPoints;
	[SerializeField] private GlobalTurnController globalTurnController;
	[SerializeField] private UnityEngine.UI.Image fade;
	private int enemyCount = 0;
	public bool allEnemiesDead = false;
	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
	{

		globalTurnController = FindFirstObjectByType<GlobalTurnController>();

		if(turn == Turn.Lobby)
		{
			playerList = GameObject.Find("PlayerList");
			globalTurnController.GlobalLevel = 1;
			foreach(Transform unit in playerList.transform)
			{
                Destroy(unit.gameObject);
			}
		}
		Tween.Alpha(fade, 0, 0.4f).OnComplete(() => fade.gameObject.SetActive(false));
		closeGame = InputSystem.actions.FindAction("CloseGame");
		lobby = InputSystem.actions.FindAction("SwitchToLobby");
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

			// Initialize enemy spawns as well
			int numTotalEnemies = 6 + (globalTurnController.GlobalLevel * 2);
			if (numTotalEnemies > 16)
			{
				numTotalEnemies = 16;
			}
			int eCtr = 0;
			List<int> exclude = new List<int>();
			while(eCtr < numTotalEnemies)
			{
				int spawnPoint = UnityEngine.Random.Range(0, enemySpawnPoints.transform.childCount);
				while(exclude.Contains(spawnPoint))
				{
					spawnPoint = UnityEngine.Random.Range(0, enemySpawnPoints.transform.childCount);
				}
				if(!exclude.Contains(spawnPoint)) exclude.Add(spawnPoint);
				
				int enemyIndex = UnityEngine.Random.Range(0, 4);
				Debug.Log("Spawned index " + enemyIndex + " at spawn" + (spawnPoint + 1));
				GameObject newEnemy = enemyList.CreateNewEnemy(enemyIndex, enemyList.transform);
				newEnemy.transform.position = enemySpawnPoints.transform.GetChild(spawnPoint).position;
				eCtr++;
			}
			Destroy(enemySpawnPoints);
			foreach(Transform enemy in enemyList.transform)
			{
				enemy.GetComponent<Unit>().DifficultyStatBonus(globalTurnController.GlobalLevel);
			}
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

		if(SceneManager.GetActiveScene().buildIndex == 4)
		{
			foreach(Transform player in playerList.transform)
			{
				player.Rotate(new Vector3(0, 0, 180));
			}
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

		if(lobby.WasPressedThisFrame() && turn != Turn.Lobby)
		{
			SceneManager.LoadScene("Lobby Scene");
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
