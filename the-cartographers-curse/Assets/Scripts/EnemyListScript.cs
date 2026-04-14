using UnityEngine;

public class EnemyListScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public GameObject CreateNewEnemy(int index, Transform tform)
    {
        switch(index)
        {
            case 0:
                return Instantiate(Resources.Load<GameObject>("Prefabs/Enemy/EnemyRevenant"), tform);
            case 1:
                return Instantiate(Resources.Load<GameObject>("Prefabs/Enemy/EnemyRobber"), tform);
            case 2:
                return Instantiate(Resources.Load<GameObject>("Prefabs/Enemy/EnemyShade"), tform);
            case 3:
                return Instantiate(Resources.Load<GameObject>("Prefabs/Enemy/EnemySkeleBoi"), tform);
            default:
                return null;
        }
    }
}
