using UnityEngine;

public class TowerBuildSpot : MonoBehaviour, ISelectable
{

  public Vector3 towerBuildPosition;
  private bool isOccupied = false;
  public bool IsOccupied => isOccupied;
  void Start()
  {
    Vector3 pos = new Vector3(transform.position.x, 0f, transform.position.z);
    towerBuildPosition = pos;
  }

  public bool CheckOccupiedStatus()
  {
    return isOccupied;
  }

  public Vector3 GetBuildPosition()
  {
    return towerBuildPosition;
  }

  public void HideSpot()
  {
    isOccupied = true;
    gameObject.SetActive(false);
  }
  //contain build`s position and status of build ( построенная или нет)
}