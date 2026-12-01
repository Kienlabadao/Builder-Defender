using UnityEngine;

public class BuildingVisual : MonoBehaviour {
    [SerializeField] protected Building building;
    [SerializeField] private SpriteRenderer[] spriteRendererArray;
    [SerializeField] private Material defaultMaterial;
    [SerializeField] private Material highlightMaterial;
    [SerializeField] protected float buildingDestroyedShakeIntensity = 10f;
    [SerializeField] protected float buildingDestroyedShakeDuration = .5f;
    [SerializeField, Range(0f, ChromaticAberrationEffect.MAX_INTENSITY)]
    protected float buildingDestroyedChromaticAberrationEffectIntensity = ChromaticAberrationEffect.MAX_INTENSITY;

    private bool isHighlighted = false;
    private bool isSelected = false;

    private void OnValidate() {
        buildingDestroyedChromaticAberrationEffectIntensity = Mathf.Clamp(
            buildingDestroyedChromaticAberrationEffectIntensity,
            0f,
            ChromaticAberrationEffect.MAX_INTENSITY
        );
    }

    protected virtual void Awake() {
        building.OnBuildingHovered += Building_OnBuildingHovered;
        building.OnBuildingUnhovered += Building_OnBuildingUnhovered;
        building.OnBuildingSelected += Building_OnBuildingSelected;
        building.OnBuildingDeselected += Building_OnBuildingDeselected;
        building.OnDamaged += Building_OnDamaged;
        building.OnBuildingDestroyed += Building_OnBuildingDestroyed;
    }

    protected virtual void Start() {
        Unhighlight();
    }

    protected virtual void OnDestroy() {
        building.OnBuildingHovered -= Building_OnBuildingHovered;
        building.OnBuildingUnhovered -= Building_OnBuildingUnhovered;
        building.OnBuildingSelected -= Building_OnBuildingSelected;
        building.OnBuildingDeselected -= Building_OnBuildingDeselected;
        building.OnDamaged -= Building_OnDamaged;
        building.OnBuildingDestroyed -= Building_OnBuildingDestroyed;
    }

    private void Building_OnDamaged(object sender, System.EventArgs e) {
        SoundManager.Instance.PlaySound(SoundManager.Sound.BuildingDamaged);
    }

    protected virtual void Building_OnBuildingDestroyed(object sender, System.EventArgs e) {
        SoundManager.Instance.PlaySound(SoundManager.Sound.BuildingDestroyed);
        ParticleSpawnManager.Instance.SpawnParticle(
            ParticleSpawnManager.Particle.BuildingDestroyed,
            transform.position
        );
        CameraHandler.Instance.ShakeCamera(buildingDestroyedShakeIntensity, buildingDestroyedShakeDuration);
        ChromaticAberrationEffect.Instance.StartEffect(buildingDestroyedChromaticAberrationEffectIntensity);
    }

    private void Building_OnBuildingDeselected(object sender, System.EventArgs e) {
        isSelected = false;

        SetHighlight(false);
    }

    private void Building_OnBuildingSelected(object sender, System.EventArgs e) {
        isSelected = true;

        SetHighlight(true);
    }

    private void Building_OnBuildingUnhovered(object sender, System.EventArgs e) {
        SetHighlight(false);
    }

    private void Building_OnBuildingHovered(object sender, System.EventArgs e) {
        SetHighlight(true);
    }

    private void SetHighlight(bool isHighlighted) {
        if (!this.isHighlighted && isHighlighted) {
            this.isHighlighted = true;

            Highlight();
        } else if (!isSelected && this.isHighlighted && !isHighlighted) {
            this.isHighlighted = false;

            Unhighlight();
        }
    }

    protected void Highlight() {
        foreach (SpriteRenderer spriteRenderer in spriteRendererArray) {
            spriteRenderer.material = highlightMaterial;
        }
    }

    private void Unhighlight() {
        foreach (SpriteRenderer spriteRenderer in spriteRendererArray) {
            spriteRenderer.material = defaultMaterial;
        }
    }
}
