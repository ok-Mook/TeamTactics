using UnityEngine;

public enum Team
{
    Player,
    Enemy,
    Neutral
}

public class Unit : MonoBehaviour
{
    [Header("Base Stats")]
    [Min(1)] public int str = 1;
    [Min(1)] public int end = 1;
    [Min(1)] public int agi = 1;
    [Min(1)] public int dex = 1;
    
    public Team team = Team.Player;

    private int hp;
    
    public int MaxHP => end * 3;
    public int MovementRange => agi; // agi = movement range
    public int AttackDamage => str; // str = damage
    public int Initiative => dex; // dex = initiative

    [Header("Death")]
    public Sprite deathSprite;
    private SpriteRenderer spriteRenderer;
    private Collider2D col;
    
    // Called once when object is created
    public void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        col = GetComponentInChildren<Collider2D>();
        hp = MaxHP;
    }

    // public bool isDead => hp <= 0;

    public void TakeDamage(int dmg)
    {
        hp -= dmg;
        Debug.Log($"{name} took {dmg} damage. HP now {hp}/{MaxHP}");
        
        if (hp <= 0) { Die(); }
    }

    private void Die()
    {
        Debug.Log($"{name} died.");

        // Death Sprite Check
        if (spriteRenderer != null && deathSprite != null) spriteRenderer.sprite = deathSprite;

        // Collision disabled
        if (col != null) col.enabled = false;
    }
    
    
}
