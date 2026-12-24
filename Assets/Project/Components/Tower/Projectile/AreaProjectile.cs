using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AreaProjectile : MonoBehaviour, IProjectileStrategy
{
  private int projectileDamage;
  public AreaImpactVisual visualCircle;
  public event Action OnFinish;
  private int radius = 6;
  private float impactDelay = 0.4f;
  private AreaImpactVisual areaVisual;
  public LayerMask damageMask;


  public void HitStrategy(Transform targetTr, int damage)
  {


    projectileDamage = damage;
    Vector3 pos = new Vector3(transform.position.x, 0.1f, transform.position.z);
    areaVisual = Instantiate(visualCircle, pos, visualCircle.transform.rotation);
    areaVisual.Init(radius, impactDelay);
    StartCoroutine(ImpactCoroutine());

  }

  IEnumerator ImpactCoroutine()
  {
    yield return new WaitForSeconds(impactDelay);
    Impact();
  }
  public void Impact()
  {
    HashSet<IDamageable> damageables = new HashSet<IDamageable>();

    Vector3 vector = new Vector3(transform.position.x, 1f, transform.position.z);
    Collider[] hits = Physics.OverlapSphere(vector, radius, damageMask);
    foreach (Collider hit in hits)
    {


      IDamageable damageable = hit.GetComponent<IDamageable>();
      if (!damageables.Add(damageable)) continue;
      if (damageable == null) continue;
      damageable.TakeDamage(projectileDamage);
    }

    OnFinish?.Invoke();
  }
}