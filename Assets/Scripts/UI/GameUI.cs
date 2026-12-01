using UnityEngine;

public class GameUI : MonoBehaviour {
    [SerializeField] private ResourcesUI resourcesUI;
    [SerializeField] private BuildingTypeSelectUI buildingTypeSelectUI;
    [SerializeField] private HQDamagedWarningUI hqDamagedWarningUI;
    [SerializeField] private EnemyWaveUI enemyWaveUI;
    [SerializeField] private MinimapUI minimapUI;
    [SerializeField] private BuildModeInfoUI buildModeInfoUI;
    [SerializeField] private TimerUI timerUI;

    private void Start() {
        GameManager.Instance.OnStateChanged += GameManager_OnStateChanged;
    }

    private void GameManager_OnStateChanged(object sender, System.EventArgs e) {
        if (GameManager.Instance.IsPreparingGameOver() || GameManager.Instance.IsGameOver()) {
            resourcesUI.Hide();
            buildingTypeSelectUI.Hide();
            hqDamagedWarningUI.Hide();
            enemyWaveUI.Hide();
            minimapUI.Hide();
            buildModeInfoUI.Hide();
            timerUI.Hide();
        }
    }
}
