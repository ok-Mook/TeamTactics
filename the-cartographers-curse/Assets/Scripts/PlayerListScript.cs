using UnityEngine;

public class PlayerListScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        DontDestroyOnLoad(this.gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void CreateNewUnit(int index)
    {
        switch(index)
        {
            case 0:
                Instantiate(Resources.Load<GameObject>("Prefabs/Player/Adventurer"), transform);
                break;
            case 1:
                Instantiate(Resources.Load<GameObject>("Prefabs/Player/Warrior"), transform);
                break;
            case 2:
                Instantiate(Resources.Load<GameObject>("Prefabs/Player/Ranger"), transform);
                break;
            case 3:
                Instantiate(Resources.Load<GameObject>("Prefabs/Player/Mage"), transform);
                break;
            case 4:
                Instantiate(Resources.Load<GameObject>("Prefabs/Player/MainUnit"), transform);
                break;
        }
    }
}
