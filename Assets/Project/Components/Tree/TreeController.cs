using UnityEngine;

public class TreeController : MonoBehaviour
{
  public GameObject activeTreeVisual;
  public GameObject inactiveTreeVisual;
  private TreeEntity treeEntity;
  public GameObject naturalZone;
  public GameObject buildPlaces;
  public Transform activeTreePanel;
  public Transform inactiveTreePanel;


  void Awake()
  {
    treeEntity = GetComponent<TreeEntity>();
  }

  void OnEnable()
  {
    if (treeEntity != null)
      treeEntity.OnTreeStatusChanged += ChangeTreeVisual;
  }
  void OnDisable()
  {
    if (treeEntity != null)
      treeEntity.OnTreeStatusChanged -= ChangeTreeVisual;
  }
  public void ChangeTreeVisual(bool status)
  {

    if (status)
    {
      activeTreeVisual.SetActive(true);
      inactiveTreeVisual.SetActive(false);

      naturalZone.SetActive(true);
      buildPlaces.SetActive(true);
      activeTreePanel.gameObject.SetActive(true);
      inactiveTreePanel.gameObject.SetActive(false);
    }
    else
    {
      activeTreeVisual.SetActive(false);
      inactiveTreeVisual.SetActive(true);

      naturalZone.SetActive(false);
      buildPlaces.SetActive(false);
      activeTreePanel.gameObject.SetActive(false);
      inactiveTreePanel.gameObject.SetActive(true);
    }
  }
}