using UnityEngine;
using UnityEngine.SceneManagement;

public class LaunchController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    // Update is called once per frame
    void Update()
    {
        SceneManager.LoadScene("Lobby Scene");
    
    }
}
