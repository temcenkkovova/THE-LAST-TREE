using UnityEngine;

public interface IAttackStrategy
{
  void StartStrategy(int damage, float radius, Transform target = null, Transform projectileTr = null);
}