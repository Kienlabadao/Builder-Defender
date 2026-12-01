using UnityEngine;
using UnityEngine.UI;

public class OptionsUI : MonoBehaviour {
    [SerializeField] private Slider soundSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider screenShakeIntensitySlider;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private Toggle edgeScrollingToggle;

    private void Awake() {
        soundSlider.onValueChanged.AddListener((float value) => {
            SoundManager.Instance.ChangeVolume((int)value);
        });
        musicSlider.onValueChanged.AddListener((float value) => {
            MusicManager.Instance.ChangeVolume((int)value);
        });
        screenShakeIntensitySlider.onValueChanged.AddListener((float value) => {
            CameraHandler.Instance.ChangeScreenShakeIntensity((int)value);
        });
        edgeScrollingToggle.onValueChanged.AddListener((bool value) => {
            CameraHandler.Instance.SetEdgeScrolling(value);
        });
        resumeButton.onClick.AddListener(() => {
            GameManager.Instance.TogglePauseGame();
        });
        mainMenuButton.onClick.AddListener(() => {
            SceneLoader.Load(SceneLoader.Scene.MainMenuScene);
        });
    }

    private void Start() {
        soundSlider.SetValueWithoutNotify(SoundManager.Instance.GetVolume());
        musicSlider.SetValueWithoutNotify(MusicManager.Instance.GetVolume());
        screenShakeIntensitySlider.SetValueWithoutNotify(CameraHandler.Instance.GetScreenShakeIntensity());
        edgeScrollingToggle.SetIsOnWithoutNotify(CameraHandler.Instance.GetEdgeScrolling());

        GameManager.Instance.OnGamePaused += GameManager_OnGamePaused;
        GameManager.Instance.OnGameUnpaused += GameManager_OnGameUnpaused;

        Hide();
    }

    private void OnDestroy() {
        GameManager.Instance.OnGamePaused -= GameManager_OnGamePaused;
        GameManager.Instance.OnGameUnpaused -= GameManager_OnGameUnpaused;
    }

    private void GameManager_OnGameUnpaused(object sender, System.EventArgs e) {
        Hide();
    }

    private void GameManager_OnGamePaused(object sender, System.EventArgs e) {
        Show();
    }

    public void Show() {
        soundSlider.value = SoundManager.Instance.GetVolume();
        musicSlider.value = MusicManager.Instance.GetVolume();

        gameObject.SetActive(true);
    }

    public void Hide() {
        gameObject.SetActive(false);
    }
}
