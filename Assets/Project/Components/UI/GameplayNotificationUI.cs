using DG.Tweening;
using TMPro;
using UnityEngine;

public class GameplayNotificationUI : MonoBehaviour
{
  public GameplayNotificationController gameplayNotification;
  public TMP_Text notificationField;

  private Vector3 startScale;
  private Sequence notificationSequence;
  [SerializeField] private float displayDuration = 2f;
  [SerializeField] private float animationDuration = 0.3f;


  private void Awake()
  {
    startScale = notificationField.transform.localScale;

    notificationField.transform.localScale = Vector3.zero;
    notificationField.gameObject.SetActive(false);
  }



  void OnEnable()
  {
    if (gameplayNotification == null) return;
    gameplayNotification.OnNotification += ShowNotification;
  }

  void OnDisable()
  {
    if (gameplayNotification == null) return;
    gameplayNotification.OnNotification -= ShowNotification;
    notificationSequence?.Kill();
  }

  public void ShowNotification(NotificationInfo info)
  {
    notificationSequence?.Kill();

    notificationField.text = info.notification;
    notificationField.gameObject.SetActive(true);

    notificationSequence = DOTween.Sequence();

    notificationSequence.Append(
        notificationField.transform
            .DOScale(startScale, animationDuration)
            .SetEase(Ease.OutBack)
    );

    notificationSequence.AppendInterval(displayDuration);

    notificationSequence.Append(
        notificationField.transform
            .DOScale(Vector3.zero, animationDuration)
            .SetEase(Ease.InBack)
    );

    notificationSequence.OnComplete(() =>
    {
      notificationField.gameObject.SetActive(false);
    });

  }
}