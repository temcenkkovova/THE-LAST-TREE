using System;
using UnityEngine;


public class NotificationInfo
{
  public string notification;
}
public class GameplayNotificationController : MonoBehaviour
{
  public event Action<NotificationInfo> OnNotification;
  public TreesManager treesManager;
  public BuildController buildController;
  public EnemyWaveController enemyWaveController;
  void OnEnable()
  {
    if (treesManager == null || buildController == null || enemyWaveController == null) return;
    treesManager.OnTreeAwake += SetTreeAwakeNotification;
    buildController.OnBuildTower += SetBuildTowerNotification;
    enemyWaveController.OnWaveCountChanged += SetStartWaveNotification;
  }

  void OnDisable()
  {
    if (treesManager == null || buildController == null || enemyWaveController == null) return;
    treesManager.OnTreeAwake -= SetTreeAwakeNotification;
    buildController.OnBuildTower -= SetBuildTowerNotification;
    enemyWaveController.OnWaveCountChanged -= SetStartWaveNotification;
  }
  public void SetTreeAwakeNotification()
  {
    NotificationInfo info = new NotificationInfo
    {
      notification = "The tree awakes and energy per second was increased"
    };
    OnNotification?.Invoke(info);
  }
  public void SetBuildTowerNotification()
  {
    NotificationInfo info = new NotificationInfo
    {
      notification = "The tower was built"
    };
    OnNotification?.Invoke(info);
  }
  public void SetStartWaveNotification(int wave)
  {
    NotificationInfo info = new NotificationInfo
    {
      notification = $"The {wave} wave was started"
    };
    OnNotification?.Invoke(info);
  }
}