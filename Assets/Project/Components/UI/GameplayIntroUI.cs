using UnityEngine;

public class GameplayIntroUI : MonoBehaviour
{
  public Transform introUIPanel;

  void Start()
  {
    introUIPanel.gameObject.SetActive(true);
  }
  public void OnStartButtonClicked()
  {
    introUIPanel.gameObject.SetActive(false);
    GameManager.StartGameplay();

  }
}