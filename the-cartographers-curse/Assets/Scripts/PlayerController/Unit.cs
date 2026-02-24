using UnityEngine;
using UnityEngine.Tilemaps;
using Combat;

public enum Team
{
    Player,
    Enemy,
    Neutral
}

public class Unit : MonoBehaviour, IMovable, IDamageable
{
    [Header("Base Stats")]
    [Min(1)] public int str = 1;
    [Min(1)] public int end = 1;
    [Min(1)] public int agi = 1;
    [Min(1)] public int dex = 1;
    [SerializeField] private DamageType DamageType = DamageType.Melee; // Default to Melee for now
    public DamageType damageType => DamageType;
    
    [SerializeField] private Tilemap groundMap;
    [SerializeField] private Team team = Team.Player;
    public Team Team => team;

    private int hp;

    public int MaxHP => end * 3;
    public int CurrentHP => hp;
    public bool IsAlive => hp > 0;

    public int MovementRange => agi;
    public int AttackDamage => str;
    public int Initiative => dex;

    // TODO : Has moved this turn?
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
    }
}