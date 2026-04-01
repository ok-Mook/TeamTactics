using System;
using UnityEngine;

namespace Combat {
	
	public enum DamageType { Slash, Stab, Blunt, Ash, Bone, Spirit }
	
	public interface IDamageable
	{
    	int MaxHP { get; }
    	int CurrentHP { get; }
		bool IsAlive { get; }

    	bool TakeDamage(int amount, DamageType type);
		bool HealDamage(int amount);
	}

}