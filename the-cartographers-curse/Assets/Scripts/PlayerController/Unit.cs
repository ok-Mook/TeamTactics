using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;
using Combat;

public enum Team
{
    Player,
    Enemy,
    Neutral
}

public class Unit : MonoBehaviour, IMovable, IDamageable
{
    public bool hasMoved = false;

    // Base Stats
    [Header("Base Stats")]
    [Min(1)] public int str = 1;
    [Min(1)] public int end = 1;
    [Min(1)] public int agi = 1;
    [Min(1)] public int dex = 1;
    
    // Attack Data
    [SerializeField] private AttackData[] attacks;
    public AttackData[] Attacks => attacks;
    public AttackData DefaultAttack => (attacks != null && attacks.Length > 0) ? attacks[0] : null;
    // Damage Data
    // [SerializeField] private DamageType damageType = DamageType.Melee; // Default to Melee for now
    // public DamageType DamageType => damageType;
    
    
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

    // TODO : Has moved this turn?
	public bool hasMoved;
	public bool hasAttacked;
	public bool hasSkipped;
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

    public void TakeDamage(int amount, DamageType type)
    {
        if (!IsAlive) return;
        if (amount <= 0) return;

        hp = Mathf.Max(0, hp - amount);
        Debug.Log($"{name} took {amount} damage of type {type}. HP now {hp}/{MaxHP}");

        if (hp == 0) Die();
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
        Debug.Log($"{name} moved to {pos}");
    }

    /* Combat UI Pos
    public class UIWorldFollower : MonoBehaviour
    {
        public GameObject
    }
    */ 
    
}