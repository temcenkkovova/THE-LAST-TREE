using System;

public class TreeHealth : Health
{
  public event Action<TreeHealth> OnDormant;
  public override void Die()
  {
    OnDormant?.Invoke(this);
    base.Die();


  }

}