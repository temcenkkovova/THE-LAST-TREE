using UnityEngine;

public class ProjectileCollider : MonoBehaviour
{
  private int projectileDamage;
  private Collider col;

  void Awake()
  {
    col = GetComponent<Collider>();
  }
  public void Init(int damage)
  {
    projectileDamage = damage;
    DeactivateCollider();
  }
  void OnTriggerEnter(Collider other)
  {

    if (other.TryGetComponent(out IDamageable damageable))
    {

      damageable.TakeDamage(projectileDamage);
    }
  }

  public void ActivateCollider()
  {
    col.enabled = true;
  }
  public void DeactivateCollider()
  {
    col.enabled = false;
  }
}