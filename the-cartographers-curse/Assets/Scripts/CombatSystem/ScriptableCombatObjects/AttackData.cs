using UnityEngine;
using Combat;

[CreateAssetMenu(fileName = "NewAttackData", menuName = "Game/Attack Data")]
public class AttackData : ScriptableObject
{
    public string attackName;
    public int attackDamage;
    public int attackRange;
    public DamageType type;
    // bool requiresLineOfSight;
    // Add other prefabs later -- sfx, vfx, etc. 
}