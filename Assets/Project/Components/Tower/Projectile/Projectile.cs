using UnityEngine;

public enum ProjectileState { Inactive, Flying, Impact };
public class Projectile : MonoBehaviour
{

  public bool IsActive { get; private set; } = false;
  private Transform targetTr;
  private float speed = 10f;
  private int projectileDamage;
  private ProjectileState currentState;

  private IProjectileStrategy projectileStrategy;


  void OnEnable()
  {

    projectileStrategy = GetComponent<IProjectileStrategy>();

    if (projectileStrategy != null)
      projectileStrategy.OnFinish += DeactivateProjectile;
  }
  void Update()
  {
    if (!IsActive || currentState == ProjectileState.Impact)
      return;


    if (targetTr == null || !targetTr.gameObject.activeInHierarchy)
    {
      DeactivateProjectile();
      return;
    }



    Vector3 targetPos = new Vector3(targetTr.position.x, 0f, targetTr.position.z);
    transform.position = Vector3.MoveTowards(transform.position, targetPos, speed * Time.deltaTime);

    if (transform.position == targetPos && currentState != ProjectileState.Impact)
    {
      currentState = ProjectileState.Impact;
      projectileStrategy.HitStrategy(targetTr, projectileDamage);
    }

  }
  void OnDisable()
  {
    if (projectileStrategy != null) projectileStrategy.OnFinish -= DeactivateProjectile;
    IsActive = false;
    targetTr = null;
  }

  public void ActivateProjectile(Transform targetTr, Vector3 startPosition, int damage, float radius)
  {
    projectileDamage = damage;
    currentState = ProjectileState.Flying;
    this.targetTr = targetTr;
    transform.position = startPosition;
    IsActive = true;
    gameObject.SetActive(true);


  }
  public void DeactivateProjectile()
  {
    IsActive = false;
    targetTr = null;
    currentState = ProjectileState.Inactive;
    gameObject.SetActive(false);
  }
}