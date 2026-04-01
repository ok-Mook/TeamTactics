using UnityEngine;
using Combat;

// Damage math - Applying Effects (HP, statuses, death triggers)
public class CombatSystem : MonoBehaviour
{
    public void Resolve(Unit attacker, Unit defender, UnitAbility ability)
    {
        if (attacker == null || defender == null || ability == null) return;
        if (!attacker.IsAlive || !defender.IsAlive) return;

        if (ability.isMelee)
        {
            int damage = Mathf.Max(0, ability.damage + attacker.StrengthDamageBonus);
            defender.TakeDamage(damage, ability.type);
        }
        
        if (ability.isRanged)
        {
            int damage = Mathf.Max(0, ability.damage + attacker.DexterityDamageBonus);
            defender.TakeDamage(damage, ability.type);
        }

        if (ability.appliesTimedEffect)
        {
            defender.ApplyEffect(attacker, ability);
        }

        // TODO : Resistances, Type Modifiers, Crit, Armor, etc.
		// TODO : Maybe move heal logic here?
    }
}