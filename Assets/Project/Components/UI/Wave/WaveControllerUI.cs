using TMPro;
using UnityEngine;

public class WaveControllerUI : MonoBehaviour
{

  public TMP_Text waveCountField;
  public TMP_Text timerField;

  public EnemyWaveController enemyWaveController;

  void Start()
  {

  }

  void OnEnable()
  {
    if (enemyWaveController == null) return;
    enemyWaveController.OnWaveCountChanged += ShowWaveCount;
    enemyWaveController.OnSpawnGroupTimerChanged += ShowSpawnTimer;
  }

  void OnDisable()
  {
    if (enemyWaveController == null) return;
    enemyWaveController.OnWaveCountChanged -= ShowWaveCount;
    enemyWaveController.OnSpawnGroupTimerChanged -= ShowSpawnTimer;
  }

  public void ShowWaveCount(int count)
  {
    waveCountField.text = count.ToString();
  }
  public void ShowSpawnTimer(float time)
  {
    timerField.text = $"{time.ToString("F0")}s";
  }
}