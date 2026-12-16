using UnityEngine;

public class NatureZoneTrigger : MonoBehaviour
{


  private NatureZoneController natureZoneController;

  void Awake()
  {
    natureZoneController = GetComponentInParent<NatureZoneController>();
  }

  void OnTriggerEnter(Collider other)
  {



    if (other.TryGetComponent(out ISlowable slow))
    {


      slow.SetSlow(natureZoneController.slowMovementPercentage);
    }
  }
  void OnTriggerExit(Collider other)
  {


    if (other.TryGetComponent(out ISlowable slow))
    {


      slow.RemoveSlow();
    }
  }
}