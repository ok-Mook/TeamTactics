using UnityEngine;

public class GlobalTurnController : MonoBehaviour
{
    // Increase as player goes through more levels, later levels get harder
    public int GlobalLevel = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DontDestroyOnLoad(gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
