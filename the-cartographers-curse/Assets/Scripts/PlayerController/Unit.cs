using System.Collections;
using System.Collections.Generic;
using Combat;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;
using Random = UnityEngine.Random;
using PrimeTween;
using UnityEngine.InputSystem;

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
		hasWaited = false;
		SetUnwaited();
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

    [SerializeField] private DmgNumberScript DmgNumber;

	// Team
	[SerializeField] private Team team;
	public Team Team => team;

	// Unit Type
	[SerializeField] private Type type;
	public Type Type => type;
	
	// Unit Inventory
    [SerializeField] private Inventory inventory;
    public Inventory Inventory => inventory;
	
	// Actions
	public bool hasMoved;
	public bool hasActed;
	public bool hasWaited;

	[Header("Death")]
	public Sprite deathSprite;

	// Active Effects
	private List<ActiveEffect> activeEffects = new();
	public IReadOnlyList<ActiveEffect> ActiveEffects => activeEffects;
	private Collider2D col;
	private SpriteRenderer spriteRenderer;
	
	// Abilities
	public IReadOnlyList<UnitAbility> Abilities => abilities;
	public UnitAbility DefaultAbility => abilities != null && abilities.Count > 0 ? abilities[0] : null;
	
	// Bonuses
	public int StrengthDamageBonus => currentStr / 2; // +1 melee attackdamage per 2 strength
	public int DexterityDamageBonus => currentDex / 2; // +1 ranged attackdamage per 2 dex
	public float CriticalStrikeChance => currentDex * 0.02f; // TODO

    
    // Mana
    private int mana;

    public int Strength => STR;

	public bool playingAnim = false;

    private void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        col = GetComponentInChildren<Collider2D>();
        currentHP = maxHP;
		inventory = GetComponentInChildren<Inventory>();
        mana = maxMana;
        AssignGroundMap();
        Debug.Log(currentHP);
    }

	private void Update()
	{
		// healthBar
		// only show if hp below max
		if(currentHP < maxHP)
		{
			DmgNumber.ResolveHealthBar(this, transform);
		} else
		{
			DmgNumber.HideHealthBar();
		}
		// TEMP: for testing
		// if (Keyboard.current.hKey.wasPressedThisFrame)
		// {
		// 	TakeDamage(5, DamageType.Slash);
		// }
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

        currentHP = Mathf.Max(0, currentHP - damage);
        Debug.Log($"{name} of unitType {type} took {damage} of damageType {damageType}. CurrentHP is now {currentHP}/{maxHP}");
        //Debug.Log("Name: {" + name + "} of unitType: {" + type + "} took {" + damage + "} damage of type {" + damageType + "}. CurrentHP now {hp}/{MaxHP}");

        DmgNumber.DisplayDamageNum(transform, damage, multiplier, damageType);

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
		pos.z = transform.position.z + 0.8f;
		Vector2 direction = new Vector2(pos.x, pos.y) - new Vector2(transform.position.x, transform.position.y);
		float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
		Debug.Log("Angle before rounding: " + angle);
		angle = ((float)Mathf.Round(angle / 90.0f) * 90.0f) + 90f;
		Debug.Log("Angle after rounding: " + angle);
		StartCoroutine(Move(pos, angle));
		//Debug.Log($"{name} moved to {pos}");
	}

	private IEnumerator Move(Vector3 pos, float angle)
	{
		playingAnim = true;
		Tween.Rotation(transform, new Vector3(0, 0, angle), 0.5f);
		Tween.Position(transform, transform.position + new Vector3(0,0,0.8f), 0.1f);
		Tween.Position(transform, pos, 0.5f);
		yield return new WaitForSeconds(0.5f);
		Tween.Position(transform, transform.position + new Vector3(0,0,-0.8f), 0.1f);
		yield return new WaitForSeconds(0.15f);
		playingAnim = false;
	}
	
	public IEnumerator MoveAlongPath(List<Vector3Int> path)
	{
		foreach (var cell in path)
		{
			var pos = groundMap.GetCellCenterWorld(cell);
			pos.z = transform.position.z + 0.8f;

			Vector2 direction = new Vector2(pos.x, pos.y) - new Vector2(transform.position.x, transform.position.y);
			float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
			angle = Mathf.Round(angle / 90.0f) * 90.0f + 90f;

			yield return StartCoroutine(Move(pos, angle));
		}
	}

	public IEnumerator AttackAnim(Vector3Int pos)
	{
		Vector3 targetWorld = groundMap.GetCellCenterWorld(pos);
		Vector2 direction = (Vector2)(targetWorld - transform.position);
		float angle = (Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg) + 90;
		Debug.Log("Angle before rounding: " + angle);
		playingAnim = true;

		yield return Tween.Rotation(transform, new Vector3(0, 0, angle), 0.5f).ToYieldInstruction();
		yield return new WaitForSeconds(0.1f);
		Vector3 originalPos = transform.position;
		Vector3 intermediatePos = Vector3.Lerp(transform.position, targetWorld, 0.1f);
		yield return Tween.Position(transform, intermediatePos, 0.1f);
		yield return Tween.Position(transform, originalPos, 0.3f);
		playingAnim = false;
	}

	private void ReconcileHP(int oldMaxHP, int oldBaseMaxHP)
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

	private void Die()
	{
		Debug.Log($"{name} died.");

		if (spriteRenderer != null && deathSprite != null)
			spriteRenderer.sprite = deathSprite;

		if (col != null)
			col.enabled = false;

		DmgNumber.HideHealthBar();
		Tween.Scale(this.transform, 0, 0.8f).OnComplete(() => Destroy(this.GameObject()));
	}

	public IEnumerator AddExp(int exp, HealthUIController hUI)
	{
		playingAnim = true;
		int newExp = currExp + exp;
		yield return new WaitForSeconds(0.8f);
		DmgNumber.DisplayExpNum(transform, exp);
		while(currExp < newExp) 
		{
			hUI.SetPlayerHP(this);
			currExp += 1;
			yield return new WaitForSeconds(0.01f);
		}

		if(currExp >= maxExp) StartCoroutine(LevelUp(hUI)); else playingAnim = false;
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

	public IEnumerator LevelUp(HealthUIController hUI)
	{
		level += 1;
		currExp -= maxExp;
		maxExp += 25 * level;

		yield return new WaitForSeconds(0.8f);
		hUI.DisplayPlayerStats();
		yield return new WaitForSeconds(0.6f);
		// Calculate stat gains
		if (Random.Range(0, 100) < strGrowth) { STR++; hUI.ShowPlus("STR"); // str
		hUI.SetPlayerHP(this);
		yield return new WaitForSeconds(0.6f); }
		if (Random.Range(0, 100) < endGrowth) { END++; hUI.ShowPlus("END"); // end
		currentHP = maxHP; // Heal on lvl up
		hUI.SetPlayerHP(this);
		yield return new WaitForSeconds(0.6f); }
		if (Random.Range(0, 100) < intGrowth) { INT++; hUI.ShowPlus("INT"); // int
		hUI.SetPlayerHP(this);
		yield return new WaitForSeconds(0.6f); }
		if (Random.Range(0, 100) < agiGrowth) { AGI++; hUI.ShowPlus("AGI"); // agi
		hUI.SetPlayerHP(this);
		yield return new WaitForSeconds(0.6f); }
		if (Random.Range(0, 100) < dexGrowth) { DEX++; hUI.ShowPlus("DEX"); }// dex
		hUI.SetPlayerHP(this);
		yield return new WaitForSeconds(2.5f);
		hUI.HideAllPlus();
		hUI.DisplayPlayerStats();

		playingAnim = false;

	}

	public void SetWaited()
	{
		// set model to gray
		Tween.Scale(transform, 2.5f, 0.5f);
	}
	public void SetUnwaited()
	{
		// unset model to gray
		Tween.Scale(transform, 4.0f, 0.5f);
	}

	public void DifficultyStatBonus(int globalLevel)
	{
		int ctr = 0;
		while(ctr < globalLevel - 1)
		{
			STR += 1;
			END += 1;
			INT += 1;
			AGI += 1;
			DEX += 1;
			currentHP = maxHP;
			// that's just for aesthetic purposes really
			level += 1;
			expYield += 50;
			ctr++;
		}
	}
}