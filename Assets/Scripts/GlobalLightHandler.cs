using UnityEngine;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(Light2D))]
public class GlobalLightHandler : MonoBehaviour {
    [SerializeField] private GradientHolder dayLightGradientHolder;

    private Light2D light2D;
    private Gradient dayLightGradient;

    private bool isGamePlaying;

    private void Awake() {
        light2D = GetComponent<Light2D>();

        dayLightGradient = dayLightGradientHolder.GetGradient();
    }

    private void Start() {
        GameManager.Instance.OnStateChanged += GameManager_OnStateChanged;

        isGamePlaying = GameManager.Instance.IsGamePlaying();
    }

    private void Update() {
        if (isGamePlaying) {
            light2D.color = dayLightGradient.Evaluate(GameManager.Instance.GetCurrentDayProgress());
        }
    }

    private void OnDestroy() {
        GameManager.Instance.OnStateChanged -= GameManager_OnStateChanged;
    }

    private void GameManager_OnStateChanged(object sender, System.EventArgs e) {
        isGamePlaying = GameManager.Instance.IsGamePlaying();
    }
}
