using Combat;
using UnityEngine;

public enum AbilityEffectType
{
	None,
	DamageBuff,
	Heal,
	RestoreMana
}

[CreateAssetMenu(fileName = "UnitAbility", menuName = "Scriptable Objects/UnitAbility")]
public class UnitAbility : ScriptableObject
{
	[Header("Ability Descriptors")]
	public Texture2D icon;
	public Texture2D statusIcon;
	public string abilityName;
	public string description;
	public bool isRanged;
	public bool requiresLineOfSight; // Cant shoot through walls or units (Projectiles)
	public int minRange; // i.e. Bows cant shoot adjacent
	public int maxRange;
	public int manaCost;
	public bool isMelee;
	public bool isHeal;
	public bool isBuff;
	public bool isDebuff;

	[Header("Direct Damage")]
	public int damage;

	[Header("Primary Effect")]
	public AbilityEffectType effectType = AbilityEffectType.None;
	public int effectAmount;

	[Header("Direct Damage")]
	public DamageType type;

	[Header("Timed Effect")]
	public bool appliesTimedEffect;
	public int numberOfTurns;
	public bool isStackable;

	[Header("Effect Per Turn")]
	public int damagePerTurn;
	public int agiModifier;
	public int intModifier;
	public int strModifier;
	public int dexModifier;
	public int endModifier;
	public int actionModifier;
	


	public bool InRange(Vector3Int from, Vector3Int to, int range)
	{
		var dist = Mathf.Abs(from.x - to.x) + Mathf.Abs(from.y - to.y);
		return dist >= minRange && dist <= maxRange;
	}

	// Add other prefabs later -- sfx, vfx, etc. 
}