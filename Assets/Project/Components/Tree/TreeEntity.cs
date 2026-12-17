using UnityEngine;

public class TreeEntity : MonoBehaviour
{
    public int MaxTowerAmount { get; private set; }
    private TreeHealth treeHealth;
    private int defaultHealth = 50;

    public bool IsActive;

    void Awake()
    {
        treeHealth = GetComponent<TreeHealth>();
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
        IsActive = false;
    }

    void OnDisable()
    {
        if (treeHealth != null)
            treeHealth.OnDead -= HandleTreeDead;
    }
}
