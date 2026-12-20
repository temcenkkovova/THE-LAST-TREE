using System;
using UnityEngine;

public class TreeEntity : MonoBehaviour, ISelectable
{
    public int MaxTowerAmount { get; private set; }
    private TreeHealth treeHealth;
    public int defaultHealth { get; private set; } = 50;
    public int Level { get; private set; }
    public float awakeAddEnergy = 75;


    public bool IsActive;
    public event Action<bool> OnTreeStatusChanged;


    void Awake()
    {
        treeHealth = GetComponent<TreeHealth>();

    }
    void Start()
    {
        SetTreeStatus(IsActive);
    }

    void OnEnable()
    {
        if (treeHealth != null)
        {
            treeHealth.Init(defaultHealth);
            treeHealth.OnDead += HandleTreeDead;
        }

    }

    private void HandleTreeDead()
    {
        SetTreeStatus(false);
        LifeEnergyController.ReduceEnergy(awakeAddEnergy);
    }

    void OnDisable()
    {
        if (treeHealth != null)
            treeHealth.OnDead -= HandleTreeDead;
    }

    public void SetTreeStatus(bool newStatus)
    {
        IsActive = newStatus;
        OnTreeStatusChanged?.Invoke(IsActive);

    }
}
