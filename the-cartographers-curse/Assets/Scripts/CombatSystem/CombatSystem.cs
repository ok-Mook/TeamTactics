using UnityEngine;
using Combat;

// Damage math - Applying Effects (HP, statuses, death triggers)
public class CombatSystem : MonoBehaviour
{
    public void Resolve(Unit attacker, Unit defender, AttackData attack)
    {
        if (attacker == null || defender == null || attack == null) return;
        if (!attacker.IsAlive || !defender.IsAlive) return;

        if (attack.isMelee)
        {
            int damage = Mathf.Max(0, attack.attackDamage + attacker.StrengthDamageBonus);
            defender.TakeDamage(damage, attack.type);
        }
        
        if (attack.isRanged)
        {
            int damage = Mathf.Max(0, attack.attackDamage);
            defender.TakeDamage(damage, attack.type);
        }

        // TODO : Resistances, Type Modifiers, Crit, Armor, etc.
    }
}