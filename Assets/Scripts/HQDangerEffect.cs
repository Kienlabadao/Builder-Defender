using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(Volume))]
public class HQDangerEffect : MonoBehaviour {
    [SerializeField] private float maxIntensity = .6f;
    [SerializeField] private float minIntensity = .4f;
    [SerializeField] private float effectSpeed = .4f;

    private Volume volume;
    private Vignette vignette;
    private float effectDuration;

    private void Awake() {
        volume = GetComponent<Volume>();
    }

    private void Start() {
        if (volume.profile.TryGet(out vignette)) {
            vignette.intensity.overrideState = true;
        } else {
            throw new MissingComponentException($"Vignette override is missing from the Volume Profile on {gameObject.name}.");
        }

        BuildingManager.Instance.OnHQDamagedWarningEnabled += BuildingManager_OnHQDamagedWarningEnabled;
        BuildingManager.Instance.OnHQDamagedWarningDisabled += BuildingManager_OnHQDamagedWarningDisabled;

        Hide();
    }

    private void Update() {
        effectDuration += Time.deltaTime;

        float intensity = Mathf.Lerp(minIntensity, maxIntensity, Mathf.PingPong(effectDuration, effectSpeed));

        vignette.intensity.value = intensity;
    }

    private void OnDestroy() {
        BuildingManager.Instance.OnHQDamagedWarningEnabled -= BuildingManager_OnHQDamagedWarningEnabled;
        BuildingManager.Instance.OnHQDamagedWarningDisabled -= BuildingManager_OnHQDamagedWarningDisabled;
    }

    private void BuildingManager_OnHQDamagedWarningDisabled(object sender, System.EventArgs e) {
        Hide();
    }

    private void BuildingManager_OnHQDamagedWarningEnabled(object sender, System.EventArgs e) {
        Show();
    }

    private void Show() {
        effectDuration = 0f;
        vignette.intensity.value = minIntensity;

        gameObject.SetActive(true);
    }

    public void Hide() {
        vignette.intensity.value = 0f;

        gameObject.SetActive(false);
    }
}
