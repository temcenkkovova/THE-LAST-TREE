using System.Collections.Generic;
using UnityEngine;

public class EnemyEntity : MonoBehaviour
{
  private int defaultHealth = 100;

  private int defaultAttackDamage = 5;

  private float defaultMoveSpeed = 2f;
  private float defaultAttackSpeed = 2f;

  private float defaultAttackRadius = 1f;

  private EnemyHealth enemyHealth;
  private EnemyMovement enemyMovement;
  private EnemyAttack enemyAttack;

  public static List<EnemyEntity> enemies = new List<EnemyEntity>();

  public ProjectileCollider projectileCollider;
  void Awake()
  {
    enemyHealth = GetComponent<EnemyHealth>();
    enemyMovement = GetComponent<EnemyMovement>();
    enemyAttack = GetComponent<EnemyAttack>();

  }

  void Start()
  {
    projectileCollider.Init(defaultAttackDamage);
    if (enemyHealth != null)
      enemyHealth.Init(defaultHealth);

    if (enemyMovement != null)
      enemyMovement.Init(defaultMoveSpeed, defaultAttackRadius);

    if (enemyAttack != null)
    {
      enemyAttack.Init(defaultAttackSpeed, defaultAttackDamage, defaultAttackRadius);
    }
  }

  void OnDisable()
  {
    enemies.Remove(this);
  }

  void OnEnable()
  {
    enemies.Add(this);
  }

}