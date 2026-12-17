
using UnityEngine;

public class TreeSpawnGroup : MonoBehaviour
{
  private TreeEntity treeEntity;
  public Transform[] spawnPoints;

  void Awake()
  {
    treeEntity = GetComponent<TreeEntity>();
  }
  void Start()
  {

  }

  public Vector3 GetRandomSpawnPoint()
  {

    int random = Random.Range(0, spawnPoints.Length);
    Vector3 randomPos = spawnPoints[random].position;



    return randomPos;
  }

  public TreeEntity GetTree()
  {
    return treeEntity;
  }
}