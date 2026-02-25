using UnityEngine;
using Combat;

[CreateAssetMenu(fileName = "AttackData", menuName = "Scriptable Objects/AttackData")]
public class AttackData : ScriptableObject
{
    public string attackName;
    public int attackDamage;
    public int attackRange;
    public DamageType type;

    // Ranged Attacks
    public bool isRanged;
    public bool requiresLineOfSight; // Cant shoot through walls or units
    public int minRange; // i.e. Bows cant shoot adjacent
    public int maxRange;
    s

    public static bool InRange(Vector3Int from, Vector3Int to, int range)
    {
        int dist = Mathf.Abs(from.x - to.x) + Mathf.Abs(from.y - to.y);
        return dist <= range;
    }
    
    // Add other prefabs later -- sfx, vfx, etc. 
}