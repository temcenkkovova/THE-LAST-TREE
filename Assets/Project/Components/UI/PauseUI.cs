using UnityEngine;

public class PauseUI : MonoBehaviour
{
  public Transform pausePanel;


  void Start()
  {
    pausePanel.gameObject.SetActive(false);

  }
  void OnEnable()
  {
    GameManager.OnStateChanged += ValidatePauseState;
  }
  void OnDisable()
  {
    GameManager.OnStateChanged -= ValidatePauseState;
  }
  public void ValidatePauseState(GameState gameState)
  {
    if (gameState == GameState.Pause)
    {
      pausePanel.gameObject.SetActive(true);
    }
    else
    {
      pausePanel.gameObject.SetActive(false);
    }
  }


}