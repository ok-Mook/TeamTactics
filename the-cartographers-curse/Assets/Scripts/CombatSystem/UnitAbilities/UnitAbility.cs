using UnityEngine;
using Combat;

[CreateAssetMenu(fileName = "UnitAbility", menuName = "Scriptable Objects/UnitAbility")]
public class UnitAbility : ScriptableObject
{
    public Texture2D icon;
    public string abilityName;
	public string description;
    public int damage;
    public int manaCost;
	public int numberOfTurns;
    public DamageType type;
    public bool isMelee;
    public bool isHeal;
    
    // Ranged Attacks
    public bool isRanged;
    public bool requiresLineOfSight; // Cant shoot through walls or units (Projectiles)
    public int minRange; // i.e. Bows cant shoot adjacent
    public int maxRange;
    

    public bool InRange(Vector3Int from, Vector3Int to, int range)
    {
        int dist = Mathf.Abs(from.x - to.x) + Mathf.Abs(from.y - to.y);
        return dist >= minRange && dist <= maxRange;
    }

    // TODO
    public bool HasLineOfSight(Vector3Int from, Vector3Int to)
    {
        return true;
    }
    
    // Add other prefabs later -- sfx, vfx, etc. 
}