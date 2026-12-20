using System;
using DG.Tweening;
using UnityEngine;

public class EnemyAnimations : MonoBehaviour
{


  private EnemyAttack enemyAttack;
  public Transform handWeaponTr;
  private Sequence attackSequence;
  private Vector3 defaultRotation;
  public event Action OnFinishAttackAnimation;
  public event Action OnStartAttackAnimation;

  public event Action OnHitWindowOpened;
  public event Action OnHitWindowClosed;


  void Awake()
  {
    enemyAttack = GetComponent<EnemyAttack>();
    defaultRotation = handWeaponTr.localEulerAngles;
  }



  private void PlayAttackAnimation()
  {
    if (attackSequence != null && attackSequence.IsActive()) return;

    attackSequence = DOTween.Sequence();

    attackSequence.Append(handWeaponTr.DOLocalRotate(defaultRotation + new Vector3(-60, 0, 0), 0.3f).SetEase(Ease.OutQuad));
    attackSequence.AppendCallback(() => HandleHitWindowOpened());
    attackSequence.Append(handWeaponTr.DOLocalRotate(defaultRotation + new Vector3(80, 0, 0), 0.15f).SetEase(Ease.InQuad));
    attackSequence.AppendCallback(() => HandleHitWindowClosed());
    attackSequence.Append(handWeaponTr.DOLocalRotate(defaultRotation, 0.3f).SetEase(Ease.OutQuad));
    attackSequence.OnComplete(HandleFinishAttackAnimation);

  }
  private void HandleHitWindowOpened()
  {

    // OnHitWindowOpened?.Invoke();

  }
  private void HandleFinishAttackAnimation()
  {
    // OnFinishAttackAnimation?.Invoke();

  }

  private void HandleHitWindowClosed()
  {
    // OnHitWindowClosed?.Invoke();
  }
  void OnEnable()
  {
    // if (enemyAttack == null) return;
    // enemyAttack.OnAttacking += PlayAttackAnimation;
  }
  void OnDisable()
  {
    // attackSequence?.Kill();
    // handWeaponTr.localEulerAngles = defaultRotation;
    // if (enemyAttack == null) return;
    // enemyAttack.OnAttacking -= PlayAttackAnimation;


  }
}