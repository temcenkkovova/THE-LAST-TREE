using UnityEngine;

public class TreeEntity : MonoBehaviour
{
    public int MaxTowerAmount { get; private set; }
    private TreeHealth treeHealth;
    private int defaultHealth = 50;

    void Awake()
    {
        treeHealth = GetComponent<TreeHealth>();
    }
    void Start()
    {
        if (treeHealth != null)
            treeHealth.Init(defaultHealth);
    }
}
