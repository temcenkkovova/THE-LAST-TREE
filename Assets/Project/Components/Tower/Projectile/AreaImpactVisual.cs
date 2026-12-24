using System;
using DG.Tweening;
using UnityEngine;

public class AreaImpactVisual : MonoBehaviour
{



  private Sequence sequence;

  public void Init(int radius, float delay)
  {
    sequence?.Kill();
    sequence = DOTween.Sequence();
    sequence.Append(transform.DOScale(transform.localScale * radius, delay));


    Destroy(gameObject, delay + 0.1f);
  }



}