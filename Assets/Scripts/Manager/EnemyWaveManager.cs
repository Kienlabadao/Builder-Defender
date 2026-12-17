using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[AutoStaticsCleanup]
public partial class EnemyWaveManager : MonoBehaviour {
    public static EnemyWaveManager Instance { get; private set; }

    public event EventHandler OnWaveNumberChanged;
    public event EventHandler OnStateChanged;

    public enum State {
        WaitingToSpawnNextWave,
        SpawningWave,
        GameOver,
    }

    public enum NextWaveBehavior {
        KillRemainingEnemies,
        StartAfterSpawning,
    }

    [SerializeField] private WaveSpawningListSO waveSpawningListSO;
    [SerializeField] private Transform[] spawnPositionTransformArray;
    [SerializeField] private Transform nextWaveSpawnPositionTransform;
    [SerializeField] private bool isInfiniteWave;
    [SerializeField] private Dictionary<EnemySO, int> extraWaveSpawnExtraAmountDictionary;
    [SerializeField] private float nextWaveSpawnTimerMax = 10f;
    [SerializeField] private float nextEnemySpawnTimerMaxOffset = .2f;
    [SerializeField] private float enemySpawnPositionMaxOffset = 10f;
    [SerializeField] private float healthMultiplierIncrement = .5f;
    [SerializeField] private int wavesPerHealthMultiplierIncrease = 5;
    [SerializeField] private float startingHealthMultiplier = 1f;
    [SerializeField] private float damageMultiplierIncrement = 1f;
    [SerializeField] private int wavesPerDamageMultiplierIncrease = 10;
    [SerializeField] private float startingDamageMultiplier = 1f;
    [SerializeField] private float moveSpeedMultiplierIncrement = .25f;
    [SerializeField] private int wavesPerMoveSpeedMultiplierIncrease = 5;
    [SerializeField] private float startingMoveSpeedMultiplier = 1f;
    [SerializeField] private NextWaveBehavior nextWaveBehavior = NextWaveBehavior.KillRemainingEnemies;

    private State state = State.WaitingToSpawnNextWave;
    private float nextWaveSpawnTimer;
    private float nextEnemySpawnTimer;
    private WaveSpawningSO[] waveSpawningSOArray;
    private WaveSpawningData[] lastDefinedWaveSpawningDataArray;
    private List<WaveSpawningData> currentWaveSpawningDataList;
    private List<Enemy> spawnedEnemyList;
    private Transform spawnPositionTransform;
    private int waveNumber = 0;
    private int extraWaveNumber = 0;
    private float healthMultiplier;
    private float moveSpeedMultiplier;
    private float damageMultiplier;

    private void Awake() {
        if (Instance != null && Instance != this) {
            Debug.LogError("There is more than one EnemyWaveManager instance!");
        }
        Instance = this;

        nextWaveSpawnTimer = nextWaveSpawnTimerMax;
        healthMultiplier = startingHealthMultiplier;
        damageMultiplier = startingDamageMultiplier;
        moveSpeedMultiplier = startingMoveSpeedMultiplier;

        currentWaveSpawningDataList = new List<WaveSpawningData>();
        spawnedEnemyList = new List<Enemy>();

        waveSpawningSOArray = waveSpawningListSO.waveSpawningSOArray;
        lastDefinedWaveSpawningDataArray =
            waveSpawningSOArray[^1].waveSpawningDataArray;
        SetSpawningPositionTransform();
    }

    private void Update() {
        switch (state) {
            case State.WaitingToSpawnNextWave:
                nextWaveSpawnTimer -= Time.deltaTime;

                if (nextWaveSpawnTimer <= 0f) {
                    ChangeState(State.SpawningWave);
                }

                break;
            case State.SpawningWave:
                HandleWaveSpawning();

                break;
            case State.GameOver:
                break;
            default:
                throw new NotImplementedException($"State {state} not implemented!");
        }
    }

    private void EnemyDie(Enemy enemy) {
        spawnedEnemyList.Remove(enemy);

        if (nextWaveBehavior == NextWaveBehavior.KillRemainingEnemies) {
            if (spawnedEnemyList.Count <= 0 && currentWaveSpawningDataList.Count <= 0) {
                ChangeState(State.WaitingToSpawnNextWave);
            }
        }
    }

    private void HandleIncreaseMultiplier() {
        if (waveNumber % wavesPerHealthMultiplierIncrease == 0) {
            healthMultiplier += healthMultiplierIncrement;
        }
        if (waveNumber % wavesPerDamageMultiplierIncrease == 0) {
            damageMultiplier += damageMultiplierIncrement;
        }
        if (waveNumber % wavesPerMoveSpeedMultiplierIncrease == 0) {
            moveSpeedMultiplier += moveSpeedMultiplierIncrement;
        }
    }

    private void InitializeWave() {
        if (waveNumber <= waveSpawningSOArray.Length) {
            foreach (WaveSpawningData waveSpawningData in waveSpawningSOArray[waveNumber - 1].waveSpawningDataArray) {
                currentWaveSpawningDataList.Add(new WaveSpawningData(waveSpawningData));
            }
        } else if (isInfiniteWave) {
            extraWaveNumber++;

            foreach (WaveSpawningData waveSpawningData in lastDefinedWaveSpawningDataArray) {
                if (extraWaveSpawnExtraAmountDictionary.TryGetValue(waveSpawningData.enemySO, out int spawnAmount)) {
                    WaveSpawningData newWaveSpawningData = new(waveSpawningData);
                    newWaveSpawningData.spawnAmount += spawnAmount * extraWaveNumber;

                    currentWaveSpawningDataList.Add(newWaveSpawningData);
                } else {
                    currentWaveSpawningDataList.Add(new WaveSpawningData(waveSpawningData));
                }
            }
        } else {
            ChangeState(State.GameOver);
        }

        OnWaveNumberChanged?.Invoke(this, EventArgs.Empty);
    }

    private void HandleWaveSpawning() {
        if (currentWaveSpawningDataList.Count > 0) {
            nextEnemySpawnTimer -= Time.deltaTime;

            if (nextEnemySpawnTimer <= 0f) {
                nextEnemySpawnTimer = UnityEngine.Random.Range(0f, nextEnemySpawnTimerMaxOffset);

                Vector3 spawnPosition = spawnPositionTransform.position + UtilsClass.GetRandomDir() * UnityEngine.Random.Range(0f, enemySpawnPositionMaxOffset);
                int waveSpawningDataIndex = UnityEngine.Random.Range(0, currentWaveSpawningDataList.Count - 1);
                WaveSpawningData waveSpawningData = currentWaveSpawningDataList[waveSpawningDataIndex];

                spawnedEnemyList.Add(
                    EnemySpawnManager.Instance.SpawnEnemy(
                        waveSpawningData.enemySO,
                        spawnPosition, EnemyDie,
                        healthMultiplier,
                        damageMultiplier,
                        moveSpeedMultiplier
                    )
                );
                waveSpawningData.spawnAmount--;

                if (waveSpawningData.spawnAmount <= 0) {
                    currentWaveSpawningDataList.Remove(waveSpawningData);
                }

                if (currentWaveSpawningDataList.Count <= 0) {
                    nextWaveSpawnPositionTransform.gameObject.SetActive(false);
                }
            }
        } else if (nextWaveBehavior == NextWaveBehavior.StartAfterSpawning) {
            ChangeState(State.WaitingToSpawnNextWave);
        }
    }

    private void SetSpawningPositionTransform() {
        spawnPositionTransform = spawnPositionTransformArray[UnityEngine.Random.Range(0, spawnPositionTransformArray.Length)];
        nextWaveSpawnPositionTransform.position = spawnPositionTransform.position;
    }

    private void ChangeState(State state) {
        this.state = state;

        switch (state) {
            case State.WaitingToSpawnNextWave:
                nextWaveSpawnTimer = nextWaveSpawnTimerMax;
                nextWaveSpawnPositionTransform.gameObject.SetActive(true);

                SetSpawningPositionTransform();

                break;
            case State.SpawningWave:
                waveNumber++;

                HandleIncreaseMultiplier();
                InitializeWave();

                break;
            case State.GameOver:
                throw new NotImplementedException($"Finite wave not implemented!");
            default:
                throw new NotImplementedException($"State {state} not implemented!");
        }

        OnStateChanged?.Invoke(this, EventArgs.Empty);
    }

    public bool IsWaitingToSpawnNextWave() {
        return state == State.WaitingToSpawnNextWave;
    }

    public float GetNextWaveSpawnTimer() {
        return nextWaveSpawnTimer;
    }

    public int GetWaveNumber() {
        return waveNumber;
    }

    public int GetWavesSurvivedNumber() {
        return waveNumber - 1;
    }

    public Vector3 GetSpawnPosition() {
        return spawnPositionTransform.position;
    }
}
