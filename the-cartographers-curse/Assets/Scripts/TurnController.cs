using UnityEngine;

public enum Turn
{
    Player,
    Enemy
}

public class TurnController : MonoBehaviour
{
    [SerializeField] public Turn turn = Turn.Player;
    private GameObject playerList;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // TODO: Initialize player spawns and turns
        playerList = GameObject.Find("PlayerList");
        foreach(Transform player in playerList.transform)
        {
            var playerUnit = player.GetComponent<Unit>();
            playerUnit.hasMoved = false;
            playerUnit.hasActed = false;
            playerUnit.hasWaited = false;
            playerUnit.AssignGroundMap();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
