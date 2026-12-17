using UnityEngine;

public class EnemySpawner : MonoBehaviour
{



  public void SpawnEnemy(EnemyEntity enemy, Vector3 spawnPos, TreeEntity treeEntity)
  {

    Vector3 spawnPoint = new Vector3(spawnPos.x, 0f, spawnPos.z);
    EnemyEntity spawnedEnemy = Instantiate(enemy, spawnPoint, Quaternion.identity);
    spawnedEnemy.GetComponent<EnemyTarget>().SetTarget(treeEntity);
  }
}