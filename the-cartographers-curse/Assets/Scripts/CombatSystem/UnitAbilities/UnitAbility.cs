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
	public string abilityName;
	public string description;
	public bool isRanged;
	public bool requiresLineOfSight;
	public int minRange;
	public int maxRange;
	public int manaCost;
	public bool isMelee;
	public bool isBuff;
	public bool isHeal;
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

	public bool HasLineOfSight(Vector3Int from, Vector3Int to)
	{
		return true;
	}
}
