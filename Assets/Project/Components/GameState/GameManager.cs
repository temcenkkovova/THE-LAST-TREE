using System;
using UnityEngine;

public enum GameState { Gameplay, Pause, Preparing };
public class GameManager : MonoBehaviour
{

  static public GameState CurrentState { get; private set; }
  static public event Action<GameState> OnStateChanged;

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
    ChangeState(GameState.Pause);

  }

  static public void ChangeState(GameState gameState)
  {
    if (gameState == CurrentState) return;
    CurrentState = gameState;

    Time.timeScale = gameState == GameState.Gameplay ? 1f : 0f;
    OnStateChanged?.Invoke(CurrentState);
  }
}