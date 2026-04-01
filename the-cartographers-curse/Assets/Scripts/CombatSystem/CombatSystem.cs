using UnityEngine;
using Combat;

// Damage math - Applying Effects (HP, statuses, death triggers)
public class CombatSystem : MonoBehaviour
{
    public void Resolve(Unit attacker, Unit defender, UnitAbility ability)
    {
        if (attacker == null || defender == null || ability == null) return;
        if (!attacker.IsAlive || !defender.IsAlive) return;

        if (ability.isHeal)
        {
            defender.HealDamage(ability.damage);
            return;
        }
        
        if (ability.appliesTimedEffect)
        {
            defender.ApplyEffect(attacker, ability);
            return;
        }

        if (ability.isMelee)
        {
            int damage = Mathf.Max(0, ability.damage + attacker.StrengthDamageBonus);
            defender.TakeDamage(damage, ability.type);
            return;
        }
        
        if (ability.isRanged)
        {
            int damage = Mathf.Max(0, ability.damage + attacker.DexterityDamageBonus);
            defender.TakeDamage(damage, ability.type);
            return;
        }

        Debug.Log($"Combat action {ability} could not be resolved.");
        // TODO : Crit, Armor, etc.
    }
}