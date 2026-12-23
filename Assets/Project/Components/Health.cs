

using System;
using UnityEngine;

public class Health : MonoBehaviour, IDamageable
{
  public int CurrentHealth { get; private set; }
  public int MaxHealth { get; private set; }
  public event Action<int> OnHealthChanged;

  public event Action OnDead;
  private bool IsDead;

  public void Init(int startHealth)
  {
    IsDead = false;
    CurrentHealth = startHealth;
    MaxHealth = startHealth;
    OnHealthChanged?.Invoke(CurrentHealth);
  }

  public virtual void TakeDamage(int damage)
  {
    if (damage <= 0 || IsDead) return;
    CurrentHealth = Mathf.Max(0, CurrentHealth - damage); // to prevent CurrentHealth < 0
    OnHealthChanged?.Invoke(CurrentHealth);

    if (CurrentHealth <= 0)
    {
      IsDead = true;
      OnDead?.Invoke();
      Die();
      return;
    }

  }

  public virtual void Heal(int healValue)
  {


    if (CurrentHealth + healValue > MaxHealth)
    {
      CurrentHealth = MaxHealth;
    }
    else
    {
      CurrentHealth += healValue;
    }
    OnHealthChanged?.Invoke(CurrentHealth);
  }
  public virtual void Die()
  {

  }
}