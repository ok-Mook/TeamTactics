using UnityEngine;
using UnityEngine.Tilemaps;
using Combat;
using System.Collections.Generic;

public enum Team
{
    Player,
    Enemy,
    Neutral
}

public class Unit : MonoBehaviour, IMovable, IDamageable
{

    // Base Stats
    [Header("Base Stats")]
    [Min(1)] public int str = 1;
    [Min(1)] public int end = 1;
    [Min(1)] public int agi = 1;
    [Min(1)] public int dex = 1;
    
    // Attack Data
    [SerializeField] private List<UnitAbility> abilities = new();
    public IReadOnlyList<UnitAbility> Abilities => abilities;
    public UnitAbility DefaultAbility => (abilities != null && abilities.Count > 0) ? abilities[0] : null;
    
    [SerializeField] private Tilemap groundMap;
    [SerializeField] private Team team = Team.Player;
    public Team Team => team;
    
    // HP
    private int hp;
    public int MaxHP => end * 3;
    public int CurrentHP => hp;
    public bool IsAlive => hp > 0;


    // Stat
    public int MovementRange => agi;
    public int Strength => str;
    public int StrengthDamageBonus
    {
        get
        {
            // +1 melee attackdamage per 2 strength
            return str / 2;
        }
    }
    public int Initiative => dex;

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
    }

    public bool TakeDamage(int amount, DamageType type)
    {
        if (!IsAlive) return false;
        if (amount <= 0) return false;

        hp = Mathf.Max(0, hp - amount);
        Debug.Log($"{name} took {amount} damage of type {type}. HP now {hp}/{MaxHP}");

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
}