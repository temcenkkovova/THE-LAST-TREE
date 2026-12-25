using System;
using System.Collections.Generic;
using UnityEngine;
public enum SlowSource { Tower, Zone, Trap };
public class EnemySlowController : MonoBehaviour, ISlowable
{

  public float StrongestSlowPercentage { get; private set; } = 0;
  private Dictionary<SlowSource, float> activeSlows = new();
  private float slowTimer;

  public bool HasSlow { get; private set; }

  void Update()
  {
    if (slowTimer > 0) slowTimer -= Time.deltaTime;
    if (slowTimer <= 0)
    {
      if (activeSlows.ContainsKey(SlowSource.Tower))
      {
        RemoveSlow(SlowSource.Tower);
      }

    }

  }
  public void ApplySlow(float slowPercentage)
  {

    activeSlows[SlowSource.Zone] = slowPercentage;  // не надо проверять если ли это уже в словаре ибо индексатор сам определяет существует ли ключ

    SetStrongestSlowPercentage();

  }
  public void ApplySlow(float slowPercentage, int slowTime)
  {

    activeSlows[SlowSource.Tower] = slowPercentage;
    slowTimer = slowTime;
    SetStrongestSlowPercentage();

  }
  public void RemoveSlow(SlowSource slowSource)
  {
    if (activeSlows.Remove(slowSource)) SetStrongestSlowPercentage(); // тут тоже не надо проверку , Remove сам проверяет 
  }

  public void SetStrongestSlowPercentage()
  {
    float result = 0;
    foreach (float percentage in activeSlows.Values)
    {
      if (percentage > result) result = percentage;

    }

    StrongestSlowPercentage = result;
  }

  void OnDisable()
  {
    activeSlows.Clear();
    slowTimer = 0;
    StrongestSlowPercentage = 0;
  }
}