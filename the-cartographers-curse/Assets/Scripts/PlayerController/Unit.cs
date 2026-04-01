using System.Collections.Generic;
using Combat;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Tilemaps;
using Random = UnityEngine.Random;

public enum Team
{ Player, Enemy, Neutral }

public enum Type
{ Shade, Skeleton, Revanent, Robber, Templar }

public class Unit : MonoBehaviour, IMovable, IDamageable
{
	// Base Stats
	[Header("Base Stats")] 
	[Min(1)] public int STR = 1;
	[Min(1)] public int END = 1;
	[Min(1)] public int INT = 1;
	[Min(1)] public int AGI = 1;
	[Min(1)] public int DEX = 1;

	// Stat Modifiers
	public int currentStr
	{
		get
		{
			int total = STR;
			foreach (var effect in activeEffects)
			{total += effect.ability.strModifier;
			}
			return Mathf.Max(1, total);
		}
	}
	
	public int currentEnd
	{
		get
		{
			int total = END;
			foreach (var effect in activeEffects)
			{total += effect.ability.endModifier;
			}
			return Mathf.Max(1, total);
		}
	}
	
	public int currentInt
	{
		get
		{
			int total = INT;
			foreach (var effect in activeEffects)
			{total += effect.ability.intModifier;
			}
			return Mathf.Max(1, total);
		}
	}
	
	public int currentAgi
	{
		get
		{
			int total = AGI;
			foreach (var effect in activeEffects)
			{total += effect.ability.agiModifier;
			}
			return Mathf.Max(1, total);
		}
	}
	
	public int currentDex
	{
		get
		{
			int total = DEX;
			foreach (var effect in activeEffects)
			{total += effect.ability.dexModifier;
			}
			return total;
		}
	}

	public int unitActions = 1;
	public int currentMaxActions
	{
		get
		{
			int total = unitActions;
			foreach (var effect in activeEffects)
			{
				total += effect.ability.actionModifier;
			}
			return Mathf.Max(0, total);
		}
	}

	public int actionsRemaining;
	
	public void RefreshTurnResources()
	{
		hasActed = false;
		hasMoved = false;
		actionsRemaining = currentMaxActions;
	}
	
	// Movement Stats
	public int movementRange => currentAgi;
	public bool canMove => IsAlive;
	
	// HP
	public int baseMaxHP => END * 3;
	public int maxHP => currentEnd * 3;
	public int currentHP { get; private set; }
	public bool IsAlive => currentHP > 0;
	
	// Mana
	public int maxMana => currentInt * 3;
	public int currentMana { get; private set; }

	// Growth Rates
	[Header("Growth Rates")] 
	[Range(0, 100)] public int strGrowth;
	[Range(0, 100)] public int endGrowth;
	[Range(0, 100)] public int intGrowth;
	[Range(0, 100)] public int agiGrowth;
	[Range(0, 100)] public int dexGrowth;

	// Leveling stuff
	[Header("Level Stats")] 
	[Min(1)] public int level = 1;
	public int maxExp = 100;
	public int currExp;
	public int expYield;

	// Attack Data
	[SerializeField] private List<UnitAbility> abilities = new();

	// GroundMap
	[SerializeField] private Tilemap groundMap;

	// Team
	[SerializeField] private Team team;
	public Team Team => team;

	// Unit Type
	[SerializeField] private Type type;
	public Type Type => type;

	// Actions
	public bool hasMoved;
	public bool hasActed;
	public bool hasWaited;

	[Header("Death")]
	public Sprite deathSprite;

	// Active Effects
	private readonly List<ActiveEffect> activeEffects = new();
	private Collider2D col;
	private SpriteRenderer spriteRenderer;
	
	// Abilities
	public IReadOnlyList<UnitAbility> Abilities => abilities;
	public UnitAbility DefaultAbility => abilities != null && abilities.Count > 0 ? abilities[0] : null;
	
	// Bonuses
	public int StrengthDamageBonus => currentStr / 2; // +1 melee attackdamage per 2 strength
	public int DexterityDamageBonus => currentDex / 2; // +1 ranged attackdamage per 2 dex
	public float CriticalStrikeChance => currentDex * 0.02f; // TODO

    // Base Stats
    [Header("Base Stats")]
    [Min(1)] public int STR = 1;
    [Min(1)] public int END = 1;
    [Min(1)] public int INT = 1;
    [Min(1)] public int AGI = 1;
    [Min(1)] public int DEX = 1;
    
    // Growth Rates
    [Header("Growth Rates")]
    [Range(0, 100)]public int strGrowth = 0;
    [Range(0, 100)]public int endGrowth = 0;
    [Range(0, 100)]public int intGrowth = 0;
    [Range(0, 100)]public int agiGrowth = 0;
    [Range(0, 100)]public int dexGrowth = 0;

    // Leveling stuff
    [Header("Level Stats")]
    [Min(1)] public int level = 1;
    public int maxExp = 100;
    public int currExp = 0;
    public int expYield = 0;

    // Attack Data
    [SerializeField] private List<UnitAbility> abilities = new();
    public IReadOnlyList<UnitAbility> Abilities => abilities;
    public UnitAbility DefaultAbility => (abilities != null && abilities.Count > 0) ? abilities[0] : null;
    
    // GroundMap
    [SerializeField] private Tilemap groundMap;
    
    // Team
    [SerializeField] private Team team;
    public Team Team => team;
    
    // Unit Type
    [SerializeField] private Type type;
    public Type Type => type;
    
    // HP
    private int hp;
    public int MaxHP => END * 3;
    public int CurrentHP => hp;
    public bool IsAlive => hp > 0;
    
    // Mana
    private int mana;
    public int MaxMana => INT * 3;
    public int currentMana => mana;
    
    // Stats
    public int MovementRange => AGI;
    public int Strength => STR;
    public int StrengthDamageBonus => STR / 2; // +1 melee attackdamage per 2 strength
    public int DexterityDamageBonus => DEX / 2; // +1 ranged attackdamage per 2 dex
    public float CriticalStrikeChance => DEX * 0.02f; // TODO
    
    // Actions
	public bool hasMoved = false;
	public bool hasActed = false;
	public bool hasWaited = false;
    public bool CanMove => IsAlive;

    [Header("Death")]
    public Sprite deathSprite;
    private SpriteRenderer spriteRenderer;
    private Collider2D col;

    private void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        col = GetComponentInChildren<Collider2D>();
        hp = MaxHP;
        mana = MaxMana;
        AssignGroundMap();
    }

    public void AssignGroundMap()
    {
        groundMap = GameObject.Find("Tilemap").GetComponent<Tilemap>();
    }

    public float GetResistanceMultiplier(DamageType damageType)
    {
        switch (type)
        {
            case Type.Shade:
                switch (damageType)
                {
                    // TODO : Add Weapon Materials (ex: would be weak to silver]
                    // Weak
                    case DamageType.Spirit:
                        return 1.25f;
                    
                    // Resitant
                    case DamageType.Ash:
                        return 0.5f;
                    
                    // Immune
                    case DamageType.Stab:
                    case DamageType.Slash:
                    case DamageType.Blunt:
                    case DamageType.Bone:
                        return 0f;
                    
                    default:
                        return 1f;
                }
                
            case Type.Skeleton:
                switch (damageType)
                {
                    // Weak
                    case DamageType.Blunt:
                    case DamageType.Bone:
                        return 1.25f;
                    
                    // Resitant
                    case DamageType.Stab:
                    case DamageType.Slash:
                    case DamageType.Ash: // Unsure 
                        return 0.5f;
                    
                    default:
                        return 1f;
                }

            case Type.Revanent:
                switch (damageType)
                {
                    // Weak
                    case DamageType.Ash:
                    case DamageType.Spirit:
                        return 1.25f;
                    
                    default:
                        return 1f;
                }
                
            case Type.Robber:
                switch (damageType)
                {
                    // Weak
                    case DamageType.Ash:
                    case DamageType.Bone:
                        return 1.25f;
                    
                    default:
                        return 1f;
                }
                    
            case Type.Templar:
                switch (damageType)
                {
                    // Weak
                    case DamageType.Ash:
                    case DamageType.Bone:
                        return 1.25f;
                    
                    // Resistant
                    case DamageType.Slash:
                    case DamageType.Stab:
                    case DamageType.Blunt:
                        return .5f;
                    
                    // Immune
                    case DamageType.Spirit:
                        return 0f;
                    
                    default:
                        return 1f;
                }
            default:
                return 1f;
        }
    }
    
    public bool TakeDamage(int amount, DamageType damageType)
    {
        if (!IsAlive) return false;
        if (amount <= 0) return false;
        float multiplier = GetResistanceMultiplier(damageType);
        int damage = Mathf.FloorToInt(amount * multiplier);
        Debug.Log("Original Damage: {" + amount + "} -- Damage Multiplier: {" + multiplier + "} -- Final Damage: {" + damage + "}");

        hp = Mathf.Max(0, hp - damage);
        Debug.Log($"{name} of unitType {type} took {damage} of damageType {damageType}. HP is now {hp}/{MaxHP}");
        //Debug.Log("Name: {" + name + "} of unitType: {" + type + "} took {" + damage + "} damage of type {" + damageType + "}. HP now {hp}/{MaxHP}");

        if (hp == 0) Die();
        return true;
    }

	public bool HealDamage(int amount) {

	private void Awake()
	{
		spriteRenderer = GetComponentInChildren<SpriteRenderer>();
		col = GetComponentInChildren<Collider2D>();
		currentHP = maxHP;
		currentMana = maxMana;
	}

	public bool TakeDamage(int amount, DamageType damageType)
	{
		if (!IsAlive) return false;
		if (amount <= 0) return false;
		var multiplier = GetResistanceMultiplier(damageType);
		var damage = Mathf.FloorToInt(amount * multiplier);
		Debug.Log("Original Damage: {" + amount + "} -- Damage Multiplier: {" + multiplier + "} -- Final Damage: {" + damage + "}");

		currentHP = Mathf.Max(0, currentHP - damage);
		Debug.Log($"{name} of unitType {type} took {damage} of damageType {damageType}. HP is now {currentHP}/{maxHP}");

		if (currentHP == 0) Die();
		return true;
	}

	public bool HealDamage(int amount)
	{
		if (!IsAlive) return false;
		if (amount <= 0) return false;
		if (currentHP >= maxHP)
		{
			Debug.Log("Unit is already at full health...");
			return false;
		}

		currentHP = Mathf.Clamp(currentHP + amount, 0, maxHP);
		Debug.Log($"{name} healed {amount}. HP now {currentHP}/{maxHP}");
		return true;
	}

	public void MoveTo(Vector3Int cell)
	{
		if (groundMap == null)
		{
			Debug.LogError($"{name} has no groundMap assigned.");
			return;
		}

		var pos = groundMap.GetCellCenterWorld(cell);
		pos.z = transform.position.z;
		transform.position = pos;
		//Debug.Log($"{name} moved to {pos}");
	}

	public void AssignGroundMap()
	{
		groundMap = GameObject.Find("Tilemap").GetComponent<Tilemap>();
	}

	public void ReconcileHP(int oldMaxHP, int oldBaseMaxHP)
	{
		int newMaxHP = maxHP;
		int newBaseMaxHP = baseMaxHP;

		// Max HP decreased: clamp down
		if (newMaxHP < oldMaxHP)
		{
			currentHP = Mathf.Min(currentHP, newMaxHP);
		}

		// Max HP increased: only grant HP for bonus max above base
		else if (newMaxHP > oldMaxHP)
		{
			int oldBonusHP = Mathf.Max(0, oldMaxHP - oldBaseMaxHP);
			int newBonusHP = Mathf.Max(0, newMaxHP - newBaseMaxHP);

			int bonusIncrease = newBonusHP - oldBonusHP;
			if (bonusIncrease > 0)
			{
				currentHP += bonusIncrease;
			}

			currentHP = Mathf.Clamp(currentHP, 0, newMaxHP);
		}
	}

	public void ApplyEffect(Unit source, UnitAbility ability)
	{
		if (ability == null || !ability.appliesTimedEffect) return;

		int oldMaxHP = maxHP;
		int oldBaseMaxHP = baseMaxHP;

		if (!ability.isStackable)
		{
			foreach (var effect in activeEffects)
			{
				if (effect.ability == ability)
				{
					effect.turnsRemaining = ability.numberOfTurns;
					return;
				}
			}
		}

		activeEffects.Add(new ActiveEffect(source, ability));
		ReconcileHP(oldMaxHP, oldBaseMaxHP);

		Debug.Log($"Defender: {name} has had {ability.abilityName} applied to them for {ability.numberOfTurns} turns.");
	}

	public void ProcessStatusEffects()
	{
		int oldMaxHP = maxHP;
		int oldBaseMaxHP = baseMaxHP;

		for (int i = activeEffects.Count - 1; i >= 0; i--)
		{
			ActiveEffect effect = activeEffects[i];

			if (effect.ability == null)
			{
				activeEffects.RemoveAt(i);
				continue;
			}

			if (effect.ability.damagePerTurn > 0)
			{
				TakeDamage(effect.ability.damagePerTurn, effect.ability.type);
			}

			effect.turnsRemaining--;

			if (effect.turnsRemaining <= 0)
			{
				activeEffects.RemoveAt(i);
			}
		}

		ReconcileHP(oldMaxHP, oldBaseMaxHP);
	}

	public float GetResistanceMultiplier(DamageType damageType)
	{
		switch (type)
		{
			case Type.Shade:
				switch (damageType)
				{
					// TODO : Add Weapon Materials (ex: would be weak to silver]
					// Weak
					case DamageType.Spirit:
						return 1.25f;

					// Resitant
					case DamageType.Ash:
						return 0.5f;

					// Immune
					case DamageType.Stab:
					case DamageType.Slash:
					case DamageType.Blunt:
					case DamageType.Bone:
						return 0f;

					default:
						return 1f;
				}

			case Type.Skeleton:
				switch (damageType)
				{
					// Weak
					case DamageType.Blunt:
					case DamageType.Bone:
						return 1.25f;

					// Resitant
					case DamageType.Stab:
					case DamageType.Slash:
					case DamageType.Ash: // Unsure 
						return 0.5f;

					default:
						return 1f;
				}

			case Type.Revanent:
				switch (damageType)
				{
					// Weak
					case DamageType.Ash:
					case DamageType.Spirit:
						return 1.25f;

					default:
						return 1f;
				}

			case Type.Robber:
				switch (damageType)
				{
					// Weak
					case DamageType.Ash:
					case DamageType.Bone:
						return 1.25f;

					default:
						return 1f;
				}

			case Type.Templar:
				switch (damageType)
				{
					// Weak
					case DamageType.Ash:
					case DamageType.Bone:
						return 1.25f;

					// Resistant
					case DamageType.Slash:
					case DamageType.Stab:
					case DamageType.Blunt:
						return .5f;

					// Immune
					case DamageType.Spirit:
						return 0f;

					default:
						return 1f;
				}
			default:
				return 1f;
		}
	}

	private void Die()
	{
		Debug.Log($"{name} died.");

		if (spriteRenderer != null && deathSprite != null)
			spriteRenderer.sprite = deathSprite;

		if (col != null)
			col.enabled = false;
	}

	// For Item Abilities Later TODO
	public void AddAbility(UnitAbility ability)
	{
		if (!abilities.Contains(ability))
			abilities.Add(ability);
	}
	public void RemoveAbility(UnitAbility ability)
	{
		abilities.Remove(ability);
	}
	// For Item Abilities Later TODO

	public void LevelUp()
	{
		level += 1;
		currExp = currExp - maxExp;
		maxExp += 100;

		// Calculate stat gains
		if (Random.Range(0, 100) < strGrowth) STR++; // str
		if (Random.Range(0, 100) < endGrowth) END++; // end
		if (Random.Range(0, 100) < intGrowth) INT++; // int
		if (Random.Range(0, 100) < agiGrowth) AGI++; // agi
		if (Random.Range(0, 100) < dexGrowth) DEX++; // dex

		currentHP = maxHP; // Heal on lvl up
	}
}