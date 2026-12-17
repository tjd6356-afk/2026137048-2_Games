using System;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class CharacterStats : MonoBehaviour
{
    public enum Team { Ally, Enemy }

    [SerializeField] private Team team;
    [SerializeField, Min(1)] private int maxHealth = 100;
    [SerializeField, Min(0)] private int attackPower = 20;
    [SerializeField, Min(0)] private int defense = 5;
    [SerializeField, Tooltip("플레이 중 자동으로 갱신됩니다.")]
    private int currentHealth;

    public Team Side => team;
    public int MaxHealth => maxHealth;
    public int CurrentHealth => currentHealth;
    public int AttackPower => attackPower;
    public int Defense => defense;
    public bool IsDead => currentHealth <= 0;
    public event Action<int, int> HealthChanged;
    public event Action Died;

    private void Awake() => currentHealth = maxHealth;

    private void OnValidate()
    {
        maxHealth = Mathf.Max(1, maxHealth);
        attackPower = Mathf.Max(0, attackPower);
        defense = Mathf.Max(0, defense);
        currentHealth = Application.isPlaying
            ? Mathf.Clamp(currentHealth, 0, maxHealth) : maxHealth;
    }

    public int Attack(CharacterStats target)
    {
        if (IsDead || !target || team == target.team) return 0;
        return target.TakeDamage(attackPower);
    }

    // 실제로 감소한 체력을 반환합니다.
    public int TakeDamage(int rawDamage)
    {
        if (IsDead || rawDamage <= defense) return 0;
        int damage = Mathf.Min(currentHealth, rawDamage - defense);
        currentHealth -= damage;
        HealthChanged?.Invoke(currentHealth, maxHealth);
        if (IsDead) Died?.Invoke();
        return damage;
    }

    public void Heal(int amount)
    {
        if (IsDead || amount <= 0 || currentHealth >= maxHealth) return;
        currentHealth += Mathf.Min(amount, maxHealth - currentHealth);
        HealthChanged?.Invoke(currentHealth, maxHealth);
    }

    [ContextMenu("Test/Take 20 Raw Damage")]
    private void TestDamage()
    {
        if (Application.isPlaying) TakeDamage(20);
    }
}
