public class EnemyHealth : Health
{



  public override void Die()
  {
    LifeEnergyController.IncreaseEnergy(3f);
    Destroy(gameObject);

  }
}