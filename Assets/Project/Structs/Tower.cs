

using System;

public class Tower
{
  public int AttackDamage { get; private set; }
  public float AttackInterval { get; private set; }
  public float AttackRadius { get; private set; }
  public float UpdateCost { get; private set; }

  public int MaxLevel { get; private set; }
  public event Action OnDataChanged;

  public Tower(TowerConfig config)
  {
    AttackDamage = config.Damage;
    AttackInterval = config.Speed;
    AttackRadius = config.Radius;
    UpdateCost = config.UpdateCost;
    MaxLevel = config.MaxLevel;
  }

  public void Upgrade()
  {
    AttackDamage = AttackDamage + (int)(AttackDamage * 0.3f);
    AttackInterval -= 0.2f;
    AttackRadius += 1f;
    UpdateCost += 25f;
    OnDataChanged?.Invoke();
  }
}