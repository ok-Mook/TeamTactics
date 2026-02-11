using UnityEngine;

public enum Team
{
    Player,
    Enemy
}
public class Unit : MonoBehaviour
{
    public Team team = Team.Player;
    public int maxHP = 10;
    public int hp;

    [Header("Death")] public Sprite deathSprite;
    private SpriteRenderer spriteRenderer;
    private Collider2D col;
    
    
    public void Awake()
    {
        hp = maxHP;
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        col = GetComponentInChildren<Collider2D>();
    }

    public bool isDead => hp <= 0;

    public void TakeDamage(int dmg)
    {
        hp -= dmg;
        Debug.Log($"{name} took {dmg} damage. HP now {hp}/{maxHP}");


        if (hp <= 0) { Die(); }
    }

    private void Die()
    {
        Debug.Log($"{name} died.");

        if (spriteRenderer != null && deathSprite != null) spriteRenderer.sprite = deathSprite;

        if (col != null) col.enabled = false;
    }
    
    
}
