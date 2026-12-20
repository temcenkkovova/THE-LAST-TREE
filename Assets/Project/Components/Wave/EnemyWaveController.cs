using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class EnemyWaveController : MonoBehaviour
{

  public EnemyEntity enemyPrefab;

  public int maxEnemyPerGroupSpawn = 6;

  public float spawnIntervalBetweenSingleEnemy = 3.2f;
  public float spawnIntervalBetweenGroup = 15f;
  public float spawnGroupTimer = 0;
  public event Action<float> OnSpawnGroupTimerChanged;

  public EnemySpawner enemySpawner;
  public TreeSpawnGroup treeSpawnGroup;
  private float initialSpawnDelay = 0.2f;
  public int CurrentWaveCount { get; private set; } = 0;
  public event Action<int> OnWaveCountChanged;


  private Coroutine spawnGroupCoroutine;
  private float timerSpawnGroup;
  private float timerSpawnSingle;

  public TreesManager treesManager;

  void Start()
  {


    StartSpawning();
  }

  void Update()
  {
    if (spawnGroupTimer > 0)
    {
      spawnGroupTimer -= Time.deltaTime;
      OnSpawnGroupTimerChanged?.Invoke(spawnGroupTimer);
    }
  }

  public void StartSpawning()
  {
    if (spawnGroupCoroutine != null) return;

    spawnGroupCoroutine = StartCoroutine(SpawnGroupCoroutine());
  }

  public void StopSpawning()
  {
    if (spawnGroupCoroutine == null) return;
    StopCoroutine(spawnGroupCoroutine);
    spawnGroupCoroutine = null;
  }

  public IEnumerator SpawnGroupCoroutine()
  {
    while (true)
    {
      yield return new WaitForSeconds(initialSpawnDelay);
      yield return SpawnCoroutine();
      yield return new WaitForSeconds(spawnGroupTimer);

    }



  }
  public void ChangeWaveCount()
  {
    CurrentWaveCount++;
    OnWaveCountChanged?.Invoke(CurrentWaveCount);
    spawnGroupTimer = spawnIntervalBetweenGroup;
    OnSpawnGroupTimerChanged?.Invoke(spawnGroupTimer);
  }
  private IEnumerator SpawnCoroutine()
  {
    ChangeWaveCount();
    List<TreeSpawnGroup> groups = new List<TreeSpawnGroup>(TreesManager.treeSpawnGroups);
    for (int i = 0; i < maxEnemyPerGroupSpawn; i++)
    {
      foreach (TreeSpawnGroup group in groups)
      {
        if (group == null)
          continue;

        TreeEntity tree = group.GetTree();

        if (tree == null || !tree.IsActive)
          continue;
        enemySpawner.SpawnEnemy(
              enemyPrefab,
              group.GetRandomSpawnPoint(),
              tree
          );
      }
      if (i < maxEnemyPerGroupSpawn - 1)
        yield return new WaitForSeconds(spawnIntervalBetweenSingleEnemy);
    }
    maxEnemyPerGroupSpawn++;
    Debug.Log(maxEnemyPerGroupSpawn);
  }

}
