using System.Collections.Generic;
using UnityEngine;

public class ProjectileAttack : MonoBehaviour, IAttackStrategy
{
  private int startProjectileNumbers = 10;
  public Projectile projectilePrefab;


  private List<Projectile> createdProjectiles = new List<Projectile>();

  void Start()
  {
    CreateProjectiles();
  }
  public void StartStrategy(int damage, float radius, Transform target = null, Transform projectileTr = null)
  {
    foreach (Projectile pr in createdProjectiles)
    {
      if (pr.IsActive) continue;
      AudioManager.Instance.PlayTowerShoot(0.05f);
      pr.ActivateProjectile(target, projectileTr.position, damage, radius);
      break;
    }
  }

  public void CreateProjectiles()
  {
    for (int i = 0; i < startProjectileNumbers; i++)
    {
      Projectile projectile = Instantiate(projectilePrefab, transform);
      projectile.DeactivateProjectile();
      createdProjectiles.Add(projectile);
    }
  }
}