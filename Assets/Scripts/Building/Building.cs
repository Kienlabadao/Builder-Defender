using System;
using UnityEngine;

[RequireComponent(typeof(HealthSystem))]
public class Building : MonoBehaviour, IHasHealth, IDamageable, IHealable, ITargetable, ISelectable {
    public event EventHandler OnBuildingUnhovered;
    public event EventHandler OnBuildingHovered;
    public event EventHandler OnBuildingSelected;
    public event EventHandler OnBuildingDeselected;
    public event EventHandler OnBuildingDestroyed;
    public event EventHandler OnDamaged;
    public event EventHandler OnHealed;

    [SerializeField] private BuildingSO buildingSO;

    private HealthSystem healthSystem;
    private Action<Building> onDestroyedAction;

    private void Awake() {
        healthSystem = GetComponent<HealthSystem>();

        healthSystem.OnDied += HealthSystem_OnDied;
        healthSystem.OnHealed += HealthSystem_OnHealed;
        healthSystem.OnDamaged += HealthSystem_OnDamaged;
    }

    private void OnDestroy() {
        healthSystem.OnDied -= HealthSystem_OnDied;
        healthSystem.OnHealed -= HealthSystem_OnHealed;
        healthSystem.OnDamaged -= HealthSystem_OnDamaged;
    }

    protected virtual void HealthSystem_OnDied(object sender, EventArgs e) {
        DestroySelf();
    }

    private void HealthSystem_OnDamaged(object sender, EventArgs e) {
        OnDamaged?.Invoke(this, EventArgs.Empty);
    }

    private void HealthSystem_OnHealed(object sender, EventArgs e) {
        OnHealed?.Invoke(this, EventArgs.Empty);
    }

    protected void DestroySelf() {
        onDestroyedAction?.Invoke(this);

        OnBuildingDestroyed?.Invoke(this, EventArgs.Empty);

        Destroy(gameObject);
    }

    public bool IsHQBuilding() {
        return buildingSO.isHQBuilding;
    }

    public BuildingSO GetBuildingSO() {
        return buildingSO;
    }

    public bool TryGetResourceGeneratorData(out ResourceGeneratorData resourceGeneratorData) {
        if (CanGenerateResource()) {
            resourceGeneratorData = buildingSO.resourceGeneratorData;

            return true;
        } else {
            resourceGeneratorData = null;

            return false;
        }
    }

    public bool TryGetDefenseBuildingData(out DefenseBuildingData defenseBuildingData) {
        if (CanDefend()) {
            defenseBuildingData = buildingSO.defenseBuildingData;

            return true;
        } else {
            defenseBuildingData = null;

            return false;
        }
    }

    public bool CanBeDemolished() {
        return GetBuildingSO().canBeDemolished;
    }

    public bool CanGenerateResource() {
        return GetBuildingSO().canGenerateResource;
    }

    public bool CanDefend() {
        return GetBuildingSO().canDefend;
    }

    public float GetHealthAmountMax() {
        return buildingSO.healthAmountMax;
    }

    public float GetHealthAmount() {
        return healthSystem.GetHealthAmount();
    }

    public float GetMissingHealthAmount() {
        return GetHealthAmountMax() - GetHealthAmount();
    }

    public bool IsFullHealth() {
        return healthSystem.IsFullHealth();
    }

    public bool CanRepair() {
        return !IsFullHealth();
    }

    public void Damage(float damageAmount) {
        healthSystem.Damage(damageAmount);
    }

    public void Heal(float healAmount) {
        healthSystem.Heal(healAmount);
    }

    public void HealFull() {
        healthSystem.HealFull();
    }

    public Vector3 GetTargetPosition() {
        return transform.position;
    }

    public void Hover() {
        OnBuildingHovered?.Invoke(this, EventArgs.Empty);
    }

    public void Unhover() {
        OnBuildingUnhovered?.Invoke(this, EventArgs.Empty);
    }

    public void Select() {
        OnBuildingSelected?.Invoke(this, EventArgs.Empty);
    }

    public void Deselect() {
        OnBuildingDeselected?.Invoke(this, EventArgs.Empty);
    }

    public static Building SpawnBuilding(
        BuildingSO buildingSO,
        Vector3 position,
        Action<Building> onDestroyedBuildingAction,
        Transform parent = null
    ) {
        Building building = Instantiate(
            buildingSO.prefab,
            position,
            Quaternion.identity,
            parent
        );

        building.onDestroyedAction = onDestroyedBuildingAction;

        return building;
    }
}
