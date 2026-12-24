using System.Collections.Generic;
using UnityEngine;

public class AreaAttack : MonoBehaviour, IAttackStrategy
{
  private int startProjectileNumbers = 10;
  public Projectile projectilePrefab;

  private List<Projectile> createdProjectiles = new List<Projectile>();
  public void StartStrategy(int damage, float radius, Transform target = null, Transform projectileTr = null)
  {

  }
}