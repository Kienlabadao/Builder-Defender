using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[AutoStaticsCleanup]
public partial class GameManager : MonoBehaviour {
    public static GameManager Instance { get; private set; }

    private enum State {
        GamePlaying,
        PreparingGameOver,
        GameOver,
    }

    public event EventHandler OnStateChanged;
    public event EventHandler OnGamePaused;
    public event EventHandler OnGameUnpaused;

    [SerializeField] private SpawnDatabaseSO spawnDatabaseSO;
    [SerializeField] private float secondsPerInGameDay = 60f;
    [SerializeField] private float preparingGameOverTimerMax = 5f;

    private State state = State.GamePlaying;
    private bool isGamePaused = false;
    private float totalGameTime = 0f;
    private bool startTrasitioningFromPreparingGameOverState = false;
    private float preparingGameOverTimer;

    private void Awake() {
        if (Instance != null && Instance != this) {
            Debug.LogError("There is more than one GameManager instance!");
        }
        Instance = this;

        SpawnDatabase.Initialize(spawnDatabaseSO);

        Time.timeScale = 1f;
    }

    private void Start() {
        BuildingManager.Instance.OnHQBuildingCollapsing += BuildingManager_OnHQBuildingCollapsing;
        BuildingManager.Instance.OnHQBuildingDestroyed += BuildingManager_OnHQBuildingDestroyed;
        GameInputManager.Instance.OnMenuAction += GameInputManager_OnMenuAction;
    }

    private void Update() {
        switch (state) {
            case State.GamePlaying:
                totalGameTime += Time.deltaTime;

                break;
            case State.PreparingGameOver:
                if (startTrasitioningFromPreparingGameOverState) {
                    preparingGameOverTimer -= Time.unscaledDeltaTime;

                    if (preparingGameOverTimer <= 0f) {
                        ChangeState(State.GameOver);
                    }
                }

                break;
            case State.GameOver:
                break;
            default:
                throw new NotImplementedException($"State {state} not implemented!");
        }
    }

    private void OnDestroy() {
        BuildingManager.Instance.OnHQBuildingCollapsing -= BuildingManager_OnHQBuildingCollapsing;
        BuildingManager.Instance.OnHQBuildingDestroyed -= BuildingManager_OnHQBuildingDestroyed;
        GameInputManager.Instance.OnMenuAction -= GameInputManager_OnMenuAction;
    }

    private void GameInputManager_OnMenuAction(object sender, EventArgs e) {
        if (!IsGameOver()) {
            if (BuildingManager.Instance.IsBuildModeActive()) {
                BuildingManager.Instance.DisableBuildMode();
            } else {
                TogglePauseGame();
            }
        }
    }

    private void BuildingManager_OnHQBuildingDestroyed(object sender, System.EventArgs e) {
        startTrasitioningFromPreparingGameOverState = true;
    }

    private void BuildingManager_OnHQBuildingCollapsing(object sender, EventArgs e) {
        ChangeState(State.PreparingGameOver);
    }

    private void ChangeState(State state) {
        this.state = state;

        switch (state) {
            case State.PreparingGameOver:
                startTrasitioningFromPreparingGameOverState = false;
                preparingGameOverTimer = preparingGameOverTimerMax;
                Time.timeScale = 0f;

                break;
            case State.GameOver:
                SoundManager.Instance.PlaySound(SoundManager.Sound.GameOver);

                break;
        }

        OnStateChanged?.Invoke(this, EventArgs.Empty);
    }

    public void TogglePauseGame() {
        isGamePaused = !isGamePaused;

        if (isGamePaused) {
            Time.timeScale = 0f;

            OnGamePaused?.Invoke(this, EventArgs.Empty);
        } else {
            Time.timeScale = 1f;

            OnGameUnpaused?.Invoke(this, EventArgs.Empty);
        }
    }

    public bool IsGamePlaying() {
        return state == State.GamePlaying;
    }

    public bool IsPreparingGameOver() {
        return state == State.PreparingGameOver;
    }

    public bool IsGameOver() {
        return state == State.GameOver;
    }

    public bool IsGamePaused() {
        return isGamePaused;
    }

    public float GetTotalGameTime() {
        return totalGameTime;
    }

    public float GetCurrentDayTime() {
        return totalGameTime % secondsPerInGameDay;
    }

    public float GetCurrentDayProgress() {
        return GetCurrentDayTime() / secondsPerInGameDay;
    }
}
