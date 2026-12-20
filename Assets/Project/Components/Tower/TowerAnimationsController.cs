using System;
using UnityEngine;

public class TowerAnimationsController : MonoBehaviour
{

  private Animator animator;
  public event Action OnShootAnimationPosition;


  void Awake()
  {

    animator = GetComponent<Animator>();
  }

  public void PlayAttackAnimation()
  {

    animator.SetTrigger("Attack");
  }
  void OnEnable()
  {

  }
  void OnDisable()
  {

  }

  public void HandleOnAttackAnimationPosition()
  {
    OnShootAnimationPosition?.Invoke();
  }
}