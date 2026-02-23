using UnityEngine;

public interface IDamageable
{
    int MaxHP { get; }
    int CurrentHP { get; }
    void TakeDamage(int amount);
    bool IsAlive { get; }
}