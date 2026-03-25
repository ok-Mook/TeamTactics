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
    void Start()
    {
        // TODO: Initialize player spawns and turns
        playerList = GameObject.Find("PlayerList");
        int ctr = 0;
        foreach(Transform player in playerList.transform)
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
    void Update()
    {
        
    }
}
