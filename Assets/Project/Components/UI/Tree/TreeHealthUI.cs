using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TreeHealthUI : MonoBehaviour
{
  public TMP_Text healthField;
  public TreeHealth treeHealth;



  void Start()
  {
    if (treeHealth != null)
    {
      healthField.text = treeHealth.CurrentHealth.ToString();
      treeHealth.OnHealthChanged += ShowHealth;

    }
  }

  private void ShowHealth(int health)
  {
    healthField.text = health.ToString("F0");

  }

  void OnDisable()
  {
    if (treeHealth != null)
    {

      treeHealth.OnHealthChanged -= ShowHealth;
    }
  }
}