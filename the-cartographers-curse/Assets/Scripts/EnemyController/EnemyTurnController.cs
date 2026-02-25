using System.Collections;
using UnityEngine;

public class EnemyTurnController : MonoBehaviour
{
    [SerializeField] private TurnController turnController;
    private Coroutine enemyRoutine;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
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
        yield return new WaitForSeconds(3f);
        Debug.Log("Switching back to player turn");
        turnController.turn = Turn.Player;
        enemyRoutine = null;
    }
}
