using UnityEngine;
[CreateAssetMenu(menuName = "Tower")]
public class TowerConfig : ScriptableObject
{
  public int Damage;
  public float Speed;
  public float Radius;
  public float Cost;
  public float UpdateCost;
  public int MaxLevel;
  public TowerEntity towerPrefab;

}