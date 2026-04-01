using System;
using UnityEngine;
using UnityEngine.Tilemaps;
using Combat;
using System.Collections.Generic;

public enum Team { Player, Enemy, Neutral }

public enum Type { Shade, Skeleton, Revanent, Robber, Templar }

public class Unit : MonoBehaviour, IMovable, IDamageable
{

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

    // Unit Inventory
    [SerializeField] private Inventory inventory;
    public Inventory Inventory => inventory;
    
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
        hp = MaxHP / 2;
        mana = MaxMana;

        inventory = GetComponent<Inventory>();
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
		if (!IsAlive) return false;
		if (amount <= 0) return false;
        if (hp == MaxHP)
        {
            Debug.Log("Unit is already at full health...");
            return false;
        }
		hp = Mathf.Clamp(hp + amount,  0, MaxHP);
		Debug.Log($"{name} healed {amount}. HP now {hp}/{MaxHP}");
        return true;
    }

    private void Die()
    {
        Debug.Log($"{name} died.");

        if (spriteRenderer != null && deathSprite != null)
            spriteRenderer.sprite = deathSprite;

        if (col != null)
            col.enabled = false;
    }
    
    public void MoveTo(Vector3Int cell)
    {
        if (groundMap == null)
        {
            Debug.LogError($"{name} has no groundMap assigned.");
            return;
        }
        
        Vector3 pos = groundMap.GetCellCenterWorld(cell);
        pos.z = transform.position.z;
        transform.position = pos;
        //Debug.Log($"{name} moved to {pos}");
    }
    
    public void AddAbility(UnitAbility ability)
    {
        if (!abilities.Contains(ability))
            abilities.Add(ability);
    }

    public void RemoveAbility(UnitAbility ability)
    {
        abilities.Remove(ability);
    }

    public void LevelUp()
    {
        level += 1;
        currExp = currExp - maxExp;
        maxExp += 100;

        // Calculate stat gains
        if(UnityEngine.Random.Range(0, 100) <= strGrowth) STR++; // str
        if(UnityEngine.Random.Range(0, 100) <= endGrowth) END++; // end
        if(UnityEngine.Random.Range(0, 100) <= intGrowth) INT++; // int
        if(UnityEngine.Random.Range(0, 100) <= agiGrowth) AGI++; // agi
        if(UnityEngine.Random.Range(0, 100) <= dexGrowth) DEX++; // dex
    }
}