using UnityEngine;

public class HQBuildingVisual : BuildingVisual {
    [SerializeField] private ParticleSystem hqBuildingCollapsingParticleSystem;
    [SerializeField] private float collapsingEffectDelayTimerMax = .1f;
    [SerializeField] private float hqBuildingCollapsingShakeIntensity = 7f;
    [SerializeField] private float hqBuildingCollapsingDuration = .1f;
    [SerializeField, Range(0f, ChromaticAberrationEffect.MAX_INTENSITY)]
    private float hqBuildingCollapsingChromaticAberrationEffectIntensity = .5f;
    [SerializeField] private float hqDestroyedWarpOrthogaphicSize = 25f;

    private HQBuilding hqBuilding;
    private bool isCollapsingEffectActive;
    private float collapsingEffectDelayTimer;

    protected override void Awake() {
        base.Awake();

        hqBuilding = building as HQBuilding;

        hqBuilding.OnStateChanged += HQBuilding_OnStateChanged;
    }

    protected override void Start() {
        base.Start();

        hqBuildingCollapsingParticleSystem.gameObject.SetActive(false);
    }

    private void Update() {
        if (isCollapsingEffectActive) {
            collapsingEffectDelayTimer -= Time.unscaledDeltaTime;

            if (collapsingEffectDelayTimer <= 0) {
                collapsingEffectDelayTimer = collapsingEffectDelayTimerMax;

                SoundManager.Instance.PlaySound(SoundManager.Sound.BuildingDamaged);
                CameraHandler.Instance.ShakeCamera(hqBuildingCollapsingShakeIntensity, hqBuildingCollapsingDuration);
                ChromaticAberrationEffect.Instance.StartEffect(hqBuildingCollapsingChromaticAberrationEffectIntensity);
            }
        }
    }

    protected override void OnDestroy() {
        base.OnDestroy();

        hqBuilding.OnStateChanged += HQBuilding_OnStateChanged;
    }

    private void HQBuilding_OnStateChanged(object sender, System.EventArgs e) {
        if (hqBuilding.IsCollapsing()) {
            hqBuildingCollapsingParticleSystem.gameObject.SetActive(true);

            isCollapsingEffectActive = true;
            collapsingEffectDelayTimer = collapsingEffectDelayTimerMax;

            Highlight();
        } else {
            isCollapsingEffectActive = false;
        }
    }

    protected override void Building_OnBuildingDestroyed(object sender, System.EventArgs e) {
        SoundManager.Instance.PlaySound(SoundManager.Sound.BuildingDestroyed);
        ParticleSpawnManager.Instance.SpawnParticle(
            ParticleSpawnManager.Particle.HQBuildingDestroyed,
            transform.position
        );
        CameraHandler.Instance.ShakeCamera(buildingDestroyedShakeIntensity, buildingDestroyedShakeDuration);
        ChromaticAberrationEffect.Instance.StartEffect(buildingDestroyedChromaticAberrationEffectIntensity);
        CameraHandler.Instance.WarpOrthographicSize(hqDestroyedWarpOrthogaphicSize);
    }
}
