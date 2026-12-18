using UnityEngine;

public class PanelInfoUI : MonoBehaviour
{

  public void Init()
  {
    gameObject.SetActive(true);
  }

  public void Hide()
  {
    gameObject.SetActive(false);
  }
}