using UnityEngine;

namespace Combat {

	public enum DamageType { Physical, Ash, Bone, Spirit }

	public interface IDamageable
	{
    	int MaxHP { get; }
    	int CurrentHP { get; }
		bool IsAlive { get; }

    	void TakeDamage(int amount, DamageType type);
		void HealDamage(int amount);
	}

}