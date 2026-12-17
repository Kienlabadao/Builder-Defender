using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[AutoStaticsCleanup]
public partial class EnemySpawnManager : MonoBehaviour {
    private class EnemyPoolData {
        public PrefabPool<Enemy> enemyPool;
        public GameObject poolParent;
    }

    public static EnemySpawnManager Instance { get; private set; }

    [SerializeField] private EnemyListSO enemyListSO;
    private Dictionary<EnemySO, EnemyPoolData> enemyPoolDataDictionary;

    private void Awake() {
        if (Instance != null) {
            Debug.LogError("There is more than one EnemySpawnManager instance!");
        }
        Instance = this;

        enemyPoolDataDictionary = new Dictionary<EnemySO, EnemyPoolData>();

        foreach (EnemySO enemySO in enemyListSO.enemySOArray) {
            GameObject poolParent = new($"{enemySO.name}Pool");
            poolParent.transform.SetParent(transform);

            PrefabPool<Enemy> enemyPool = new(
                enemySO.enemyPrefab,
                poolParent.transform,
                enemySO.poolInitialSize,
                enemySO.poolMaxSize
            );

            enemyPoolDataDictionary[enemySO] = new EnemyPoolData {
                enemyPool = enemyPool,
                poolParent = poolParent
            };
        }
    }

    public Enemy SpawnEnemy(
        EnemySO enemySO,
        Vector3 position,
        Action<Enemy> onEnemyDieAction,
        float healthMultiplier = 1f,
        float damageMultiplier = 1f,
        float speedMultiplier = 1f
    ) {
        EnemyPoolData enemyPoolData = enemyPoolDataDictionary[enemySO];
        PrefabPool<Enemy> enemyPool = enemyPoolData.enemyPool;

        Enemy enemy = enemyPool.Get();
        enemy.Initialize(position, () => {
            enemyPool.Release(enemy);

            onEnemyDieAction?.Invoke(enemy);
        }, healthMultiplier, damageMultiplier, speedMultiplier);

        return enemy;
    }
}
