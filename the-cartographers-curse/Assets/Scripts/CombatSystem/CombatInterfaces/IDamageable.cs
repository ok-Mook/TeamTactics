using System;
using UnityEngine;

namespace Combat {
	
	public enum DamageType { Slash, Stab, Blunt, Ash, Bone, Spirit }
	
	public interface IDamageable
	{
    	int maxHP { get; }
    	int currentHP { get; }
		bool IsAlive { get; }

    	bool TakeDamage(int amount, DamageType type);
		bool HealDamage(int amount);
	}

}