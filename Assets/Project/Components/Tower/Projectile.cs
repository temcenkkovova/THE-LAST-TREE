using UnityEngine;

public class Projectile : MonoBehaviour
{

  public bool IsActive { get; private set; } = false;
  private Transform targetTr;
  private Vector3 defaultPosition;
  private float speed = 10f;
  private int projectileDamage;


  void Update()
  {
    if (!IsActive)
      return;


    if (targetTr == null || !targetTr.gameObject.activeInHierarchy)
    {
      DeactivateProjectile();
      return;
    }



    Vector3 targetPos = new Vector3(targetTr.position.x, 0f, targetTr.position.z);
    transform.position = Vector3.MoveTowards(transform.position, targetPos, speed * Time.deltaTime);

    if (transform.position == targetTr.position)
    {
      Debug.Log("Hit");
      if (targetTr.TryGetComponent(out IDamageable damageable))
      {
        damageable.TakeDamage(projectileDamage);
      }
      DeactivateProjectile();
    }

  }


  void OnDisable()
  {

    IsActive = false;
    targetTr = null;
  }

  public void ActivateProjectile(Transform targetTr, Vector3 startPosition, int damage)
  {
    projectileDamage = damage;
    this.targetTr = targetTr;
    transform.position = startPosition;
    IsActive = true;
    gameObject.SetActive(true);


  }
  public void DeactivateProjectile()
  {
    IsActive = false;
    targetTr = null;
    gameObject.SetActive(false);


  }



}