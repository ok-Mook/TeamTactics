using UnityEngine;

namespace Combat {

	public enum DamageType { Basic, Melee, Ranged, Ash, Bone, Spirit }

	public interface IDamageable
	{
    	int MaxHP { get; }
    	int CurrentHP { get; }
		bool IsAlive { get; }

    	void TakeDamage(int amount, DamageType type);
	}

}