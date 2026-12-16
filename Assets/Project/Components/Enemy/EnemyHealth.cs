public class EnemyHealth : Health
{



  public override void Die()
  {
    Destroy(gameObject, 0.2f);
  }
}