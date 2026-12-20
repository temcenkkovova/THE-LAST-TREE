using UnityEngine;

public class GameplayIntroUI : MonoBehaviour
{
  public Transform introUIPanel;

  public void OnStartButtonClicked()
  {
    introUIPanel.gameObject.SetActive(false);
    GameManager.StartGameplay();

  }
}