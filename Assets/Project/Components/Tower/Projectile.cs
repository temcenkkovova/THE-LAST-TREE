using UnityEngine;

public class Projectile : MonoBehaviour
{

  public bool IsActive { get; private set; } = false;
  private Transform targetTr;
  private Vector3 defaultPosition;
  private float speed = 2f;


  void Update()
  {
    if (!IsActive)
      return;


    if (targetTr == null || !targetTr.gameObject.activeInHierarchy)
    {
      DeactivateProjectile();
      return;
    }


    Vector3 offset = targetTr.position - transform.position;

    transform.position = Vector3.MoveTowards(transform.position, targetTr.position, speed * Time.deltaTime);

    if (transform.position == targetTr.position)
    {
      Debug.Log("Hit");
      DeactivateProjectile();
    }

  }
  void OnDisable()
  {

    IsActive = false;
    targetTr = null;
  }

  public void ActivateProjectile(Transform targetTr, Vector3 startPosition)
  {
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