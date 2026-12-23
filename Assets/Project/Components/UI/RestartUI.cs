using UnityEngine;

public class RestartUI : MonoBehaviour
{
  public Transform restartPanel;
  void OnEnable()
  {
    restartPanel.gameObject.SetActive(false);
  }
  public void ShowPanel()
  {
    if (GameManager.CurrentState == GameState.Pause) return;
    GameManager.SetPause();
    restartPanel.gameObject.SetActive(true);
  }
  public void HidePanel()
  {
    GameManager.UnSetPause();
    restartPanel.gameObject.SetActive(false);
  }



}