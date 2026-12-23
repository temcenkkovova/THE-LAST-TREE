using System;
using UnityEngine;

public enum GameState { Gameplay, Pause, Preparing };
public class GameManager : MonoBehaviour
{

  static public GameState CurrentState { get; private set; }
  static public event Action<GameState> OnStateChanged;

  void Start()
  {
    InputsController.OnPausePressed += Pause;
  }
  void OnDisable()
  {
    InputsController.OnPausePressed -= Pause;
  }

  void Awake()
  {
    CurrentState = GameState.Preparing;
    Time.timeScale = 0f;
  }
  static public void StartGameplay()
  {
    ChangeState(GameState.Gameplay);
  }

  static public void Pause()
  {
    if (CurrentState == GameState.Pause)
    {
      ChangeState(GameState.Gameplay);
    }
    else
    {
      ChangeState(GameState.Pause);

    }

  }
  static public void SetPause()
  {
    Time.timeScale = 0f;
  }
  static public void UnSetPause()
  {
    Time.timeScale = 1f;
  }
  static public void ChangeState(GameState gameState)
  {
    if (gameState == CurrentState) return;
    CurrentState = gameState;

    Time.timeScale = gameState == GameState.Gameplay ? 1f : 0f;
    OnStateChanged?.Invoke(CurrentState);
  }
}