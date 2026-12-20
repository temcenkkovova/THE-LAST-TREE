using DG.Tweening;
using UnityEngine;

public class NatureZoneController : MonoBehaviour
{

  public float defaultRadiusZone = 10f;
  public float slowMovementPercentage { get; private set; } = 0.6f;

  public Transform naturalZoneVisualTr;
  public SphereCollider zoneCollider;

  private TreeHealth treeHealth;
  void Start()
  {
    naturalZoneVisualTr.DOScale(defaultRadiusZone, 0.1f);
    zoneCollider.radius = defaultRadiusZone;
  }
  void Awake()
  {
    treeHealth = GetComponentInParent<TreeHealth>();
  }

  void OnEnable()
  {
    if (treeHealth != null)
      treeHealth.OnHealthChanged += CheckNaturalZoneRadius;
  }
  void OnDisable()
  {
    if (treeHealth != null)
      treeHealth.OnHealthChanged -= CheckNaturalZoneRadius;
  }
  public void CheckNaturalZoneRadius(int health)
  {
    float newRadius = defaultRadiusZone * health / treeHealth.MaxHealth;
    naturalZoneVisualTr.DOScale(newRadius, 0.5f);
    zoneCollider.radius = newRadius;
  }
}