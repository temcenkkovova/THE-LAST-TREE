using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
  public void LoadMenuScene()
  {
    SceneManager.LoadScene("Menu");

  }

  public void LoadGameplayScene()
  {
    SceneManager.LoadScene("Gameplay");
  }

  public void QuitGame()
  {
    Application.Quit();
  }

}