using UnityEngine;

public enum Turn
{
    Player,
    Enemy
}

public class TurnController : MonoBehaviour
{
    [SerializeField] public Turn turn = Turn.Player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
