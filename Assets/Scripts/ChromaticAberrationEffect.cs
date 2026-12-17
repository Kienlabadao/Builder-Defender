using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

[AutoStaticsCleanup]
[RequireComponent(typeof(Volume))]
public partial class ChromaticAberrationEffect : MonoBehaviour {
    public static ChromaticAberrationEffect Instance { get; private set; }

    public const float MAX_INTENSITY = 1f;

    [SerializeField] private float effectFadeSpeed = 1f;

    private Volume volume;
    private ChromaticAberration chromaticAberration;
    private bool isEffectActive = false;

    private void Awake() {
        if (Instance != null && Instance != this) {
            Debug.LogError("There is more than one ChromaticAberrationEffect instance!");
        }
        Instance = this;

        volume = GetComponent<Volume>();
    }

    private void Start() {
        if (volume.profile.TryGet(out chromaticAberration)) {
            chromaticAberration.intensity.overrideState = true;
        } else {
            throw new MissingComponentException($"Chromatic Aberration override is missing from the Volume Profile on {gameObject.name}.");
        }
    }

    private void Update() {
        if (isEffectActive) {
            chromaticAberration.intensity.value -= Time.unscaledDeltaTime * effectFadeSpeed;

            if (chromaticAberration.intensity.value <= 0f) {
                chromaticAberration.intensity.value = 0f;

                isEffectActive = false;
            }
        }
    }

    public void StartEffect(float intensity) {
        chromaticAberration.intensity.value = intensity;

        isEffectActive = true;
    }
}
