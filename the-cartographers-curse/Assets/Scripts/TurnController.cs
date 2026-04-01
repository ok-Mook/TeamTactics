using UnityEngine;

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

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	private void Start()
	{
		// TODO: Initialize player spawns and turns
		playerList = GameObject.Find("PlayerList");
		var ctr = 0;
		foreach (Transform player in playerList.transform)
		{
			var playerUnit = player.GetComponent<Unit>();
			playerUnit.hasMoved = false;
			playerUnit.hasActed = false;
			playerUnit.hasWaited = false;
			playerUnit.AssignGroundMap();
			player.position = spawnPoints.transform.GetChild(ctr).position;
			ctr++;
		}

		Destroy(spawnPoints);
	}

	// Update is called once per frame
	private void Update()
	{
	}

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
}