using DG.Tweening;
using TMPro;
using UnityEngine;

public class GameplayNotificationUI : MonoBehaviour
{
  public GameplayNotificationController gameplayNotification;
  public TMP_Text notificationField;
  public Transform notificationPanel;

  private Vector3 startScale;
  private Sequence notificationSequence;
  [SerializeField] private float displayDuration = 1f;
  [SerializeField] private float animationDuration = 0.3f;


  private void Awake()
  {
    startScale = notificationPanel.transform.localScale;

    notificationPanel.transform.localScale = Vector3.zero;
    notificationPanel.gameObject.SetActive(false);
  }



  void OnEnable()
  {
    if (gameplayNotification == null) return;
    GameplayNotificationController.OnNotification += ShowNotification;
  }

  void OnDisable()
  {
    if (gameplayNotification == null) return;
    GameplayNotificationController.OnNotification -= ShowNotification;
    notificationSequence?.Kill();
  }

  public void ShowNotification(NotificationInfo info)
  {
    notificationSequence?.Kill();

    notificationField.text = info.notification;
    notificationPanel.gameObject.SetActive(true);

    notificationSequence = DOTween.Sequence();

    notificationSequence.Append(
        notificationPanel.transform
            .DOScale(startScale, animationDuration)
            .SetEase(Ease.OutBack)
    );

    notificationSequence.AppendInterval(displayDuration);

    notificationSequence.Append(
        notificationPanel.transform
            .DOScale(Vector3.zero, animationDuration)
            .SetEase(Ease.InBack)
    );

    notificationSequence.OnComplete(() =>
    {
      notificationField.text = "";
      notificationPanel.gameObject.SetActive(false);
    });

  }
}