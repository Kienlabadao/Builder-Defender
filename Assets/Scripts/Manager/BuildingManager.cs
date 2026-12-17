using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

[AutoStaticsCleanup]
public partial class BuildingManager : MonoBehaviour {
    public static BuildingManager Instance { get; private set; }

    public enum BuildingPlacementError {
        NoAciveBuilding,
        CannotBePlaced,
        AreaNotClear,
        TooCloseToSameBuilding,
        TooFarFromAnotherBuilding,
        HarvesterMustNearResourceNode,
    }

    public event EventHandler<OnBuildModeActiveEventArgs> OnBuildModeActive;
    public class OnBuildModeActiveEventArgs {
        public BuildingSO activeBuildingSO;
    }
    public event EventHandler OnBuildModeInactive;
    public event EventHandler OnHQBuildingCollapsing;
    public event EventHandler OnHQBuildingDestroyed;
    public event EventHandler OnDisableBuildMode;
    public event EventHandler OnHQDamagedWarningEnabled;
    public event EventHandler OnHQDamagedWarningDisabled;
    public event EventHandler<OnResourceGeneratorAddedEventArgs> OnResourceGeneratorAdded;
    public class OnResourceGeneratorAddedEventArgs : EventArgs {
        public ResourceGenerator resourceGenerator;
    }
    public event EventHandler<OnResourceGeneratorRemovedEventArgs> OnResourceGeneratorRemoved;
    public class OnResourceGeneratorRemovedEventArgs : EventArgs {
        public ResourceGenerator resourceGenerator;
    }

    [SerializeField] private Transform buildingContainer;
    [SerializeField] private HQBuilding hqBuilding;
    [SerializeField] private float maxConstructionRadius = 25f;
    [SerializeField] private float hqDamagedWarningTimeoutTimerMax = 5f;
    [SerializeField, Range(0f, 1f)] private float hqLowHealthWarningThreshold = .2f;
    [SerializeField] private bool enforceHarvesterMustNearNodeRule = false;

    private BuildingSO activeBuildingSO;
    private bool isInteractInputRecieved = false;
    private bool isBuildModeEnabled;
    private List<ResourceGenerator> currentResourceGeneratorList;
    private bool isHQDamagedWarningActive = false;
    private bool isHQLowHP = false;
    private float hqDamagedWarningTimeoutTimer;

    private void OnValidate() {
        hqLowHealthWarningThreshold = Mathf.Clamp(hqLowHealthWarningThreshold, 0f, 1f);
    }

    private void Awake() {
        if (Instance != null && Instance != this) {
            Debug.LogError("There is more than one BuildingManager instance!");
        }
        Instance = this;

        currentResourceGeneratorList = new List<ResourceGenerator>();

        hqBuilding.OnStateChanged += HQBuilding_OnStateChanged;
        hqBuilding.OnBuildingDestroyed += HQBuilding_OnBuildingDestroyed;
        hqBuilding.OnDamaged += HQBuilding_OnDamaged;
        hqBuilding.OnHealed += HQBuilding_OnHealed;

        AddIntoCurrentResourceGeneratorList(hqBuilding);
    }

    private void Start() {
        GameInputManager.Instance.OnInteractAction += GameInputManager_OnInteractAction;
        GameManager.Instance.OnStateChanged += GameManager_OnStateChanged;

        SetSelectionEnabled(GameManager.Instance.IsGamePlaying());
    }

    private void Update() {
        HandlePlacedBuilding();
        HandleHQDamagedWarning();
    }

    private void OnDestroy() {
        GameInputManager.Instance.OnInteractAction -= GameInputManager_OnInteractAction;
        GameManager.Instance.OnStateChanged -= GameManager_OnStateChanged;

        if (hqBuilding != null) {
            hqBuilding.OnStateChanged -= HQBuilding_OnStateChanged;
            hqBuilding.OnBuildingDestroyed -= HQBuilding_OnBuildingDestroyed;
            hqBuilding.OnDamaged -= HQBuilding_OnDamaged;
            hqBuilding.OnHealed -= HQBuilding_OnHealed;
        }
    }

    private void HandlePlacedBuilding() {
        if (isBuildModeEnabled && isInteractInputRecieved) {
            isInteractInputRecieved = false;

            if (!EventSystem.current.IsPointerOverGameObject() &&
                activeBuildingSO != null) {
                if (ResourceManager.Instance.CanAfford(activeBuildingSO.constructionResourceCostArray)) {
                    Vector3 mouseWorldPosition = UtilsClass.GetMouseWorldPosition();

                    if (CanSpawnBuilding(activeBuildingSO,
                        mouseWorldPosition,
                        out List<BuildingPlacementError> buildingPlacementErrorList)
                    ) {
                        ResourceManager.Instance.SpendResource(activeBuildingSO.constructionResourceCostArray);

                        BuildingConstruction.SpawnBuildingConstruction(
                            mouseWorldPosition,
                            activeBuildingSO,
                            AddIntoCurrentResourceGeneratorList,
                            RemoveFromCurrentResourceGeneratorList,
                            buildingContainer
                        );

                        SoundManager.Instance.PlaySound(SoundManager.Sound.BuildingPlaced);
                    } else {
                        TooltipUI.Instance.ShowTextOnlyToolTip(
                            GetPlacementErrorMessage(buildingPlacementErrorList[0]),
                            true
                        );
                    }
                } else {
                    TooltipUI.Instance.ShowResourceCostToolTip(
                        "Cannot afford!",
                        activeBuildingSO.constructionResourceCostArray,
                        true
                    );
                }
            }
        }
    }

    private void HandleHQDamagedWarning() {
        if (isHQDamagedWarningActive) {
            hqDamagedWarningTimeoutTimer -= Time.deltaTime;

            if (hqDamagedWarningTimeoutTimer <= 0f) {
                SetHQDamagedWarningEnabled(false);
            }
        }
    }

    private void GameManager_OnStateChanged(object sender, EventArgs e) {
        SetSelectionEnabled(GameManager.Instance.IsGamePlaying());
    }

    private void SetSelectionEnabled(bool enabled) {
        isBuildModeEnabled = enabled;

        if (!isBuildModeEnabled) {
            DisableBuildMode();
        }
    }

    private void HQBuilding_OnStateChanged(object sender, EventArgs e) {
        if (hqBuilding.IsCollapsing()) {
            OnHQBuildingCollapsing?.Invoke(this, EventArgs.Empty);
        }

        if (hqBuilding.IsCollapsing() || hqBuilding.IsDestroyed()) {
            SetHQDamagedWarningEnabled(false);
        }
    }

    private void HQBuilding_OnHealed(object sender, EventArgs e) {
        isHQLowHP = IsHQLowHP();

        SetHQDamagedWarningEnabled(false);
    }

    private void HQBuilding_OnDamaged(object sender, EventArgs e) {
        isHQLowHP = IsHQLowHP();

        SetHQDamagedWarningEnabled(true);
    }

    private bool IsHQLowHP() {
        return hqBuilding.GetHealthAmount() / hqBuilding.GetHealthAmountMax() <= hqLowHealthWarningThreshold;
    }

    private void SetHQDamagedWarningEnabled(bool enabled) {
        if (isHQLowHP) {
            enabled = true;
        }

        if (enabled && !isHQDamagedWarningActive) {
            OnHQDamagedWarningEnabled?.Invoke(this, EventArgs.Empty);
        } else if (!enabled && isHQDamagedWarningActive) {
            OnHQDamagedWarningDisabled?.Invoke(this, EventArgs.Empty);
        }

        isHQDamagedWarningActive = enabled;

        if (isHQDamagedWarningActive) {
            hqDamagedWarningTimeoutTimer = hqDamagedWarningTimeoutTimerMax;
        }
    }

    private void HQBuilding_OnBuildingDestroyed(object sender, EventArgs e) {
        OnHQBuildingDestroyed?.Invoke(this, EventArgs.Empty);
    }

    private void GameInputManager_OnInteractAction(object sender, EventArgs e) {
        isInteractInputRecieved = true;
    }

    private bool CanSpawnBuilding(
        BuildingSO buildingSO,
        Vector3 position,
        out List<BuildingPlacementError> buildingPlacementErrorList
    ) {
        buildingPlacementErrorList = new List<BuildingPlacementError>();

        if (!buildingSO.canBePlaced) {
            buildingPlacementErrorList.Add(BuildingPlacementError.CannotBePlaced);
            Debug.LogWarning($"Building {buildingSO.name} aren't allowed to be placed!");

            return false;
        }

        BoxCollider2D boxCollider2D = buildingSO.prefab.GetComponent<BoxCollider2D>();

        Collider2D[] collider2DArray = Physics2D.OverlapBoxAll(position + (Vector3)boxCollider2D.offset, boxCollider2D.size, 0f);
        if (collider2DArray.Length != 0) {
            buildingPlacementErrorList.Add(BuildingPlacementError.AreaNotClear);
        }

        collider2DArray = Physics2D.OverlapCircleAll(position, buildingSO.minConstructionRadius);
        foreach (Collider2D collider2D in collider2DArray) {
            if (collider2D.TryGetComponent(out Building building)) {
                if (building.GetBuildingSO() != buildingSO) {
                    continue;
                }
            } else if (collider2D.TryGetComponent(out BuildingConstruction buildingConstruction)) {
                if (buildingConstruction.GetBuildingSO() != buildingSO) {
                    continue;
                }
            } else {
                continue;
            }

            buildingPlacementErrorList.Add(BuildingPlacementError.TooCloseToSameBuilding);
            break;
        }

        collider2DArray = Physics2D.OverlapCircleAll(position, maxConstructionRadius);
        bool isBuildingNearby = false;
        foreach (Collider2D collider2D in collider2DArray) {
            if (collider2D.TryGetComponent(out Building _)) {
                isBuildingNearby = true;

                break;
            }
        }

        if (!isBuildingNearby) {
            buildingPlacementErrorList.Add(BuildingPlacementError.TooFarFromAnotherBuilding);
        }

        if (enforceHarvesterMustNearNodeRule && buildingSO.canGenerateResource) {
            if (ResourceGenerator.GetNearbyResourceNodeAmount(
                buildingSO.resourceGeneratorData,
                position,
                out List<ResourceNode> _
            ) <= 0) {
                buildingPlacementErrorList.Add(BuildingPlacementError.HarvesterMustNearResourceNode);
            }
        }

        return buildingPlacementErrorList.Count == 0;
    }

    private void AddIntoCurrentResourceGeneratorList(Building building) {
        if (building.CanGenerateResource()) {
            ResourceGenerator resourceGenerator = building.GetComponent<ResourceGenerator>();

            currentResourceGeneratorList.Add(resourceGenerator);

            OnResourceGeneratorAdded?.Invoke(this, new OnResourceGeneratorAddedEventArgs {
                resourceGenerator = resourceGenerator
            });
        }
    }

    private void RemoveFromCurrentResourceGeneratorList(Building building) {
        if (building.CanGenerateResource()) {
            ResourceGenerator resourceGenerator = building.GetComponent<ResourceGenerator>();

            currentResourceGeneratorList.Remove(resourceGenerator);

            OnResourceGeneratorRemoved?.Invoke(this, new OnResourceGeneratorRemovedEventArgs {
                resourceGenerator = resourceGenerator
            });
        }
    }

    public bool CanSpawnBuildingAtPosition(
        Vector3 position,
        out List<BuildingPlacementError> buildingPlacementErrorList
    ) {
        if (activeBuildingSO) {
            return CanSpawnBuilding(activeBuildingSO, position, out buildingPlacementErrorList);
        } else {
            buildingPlacementErrorList = new List<BuildingPlacementError> { BuildingPlacementError.NoAciveBuilding };

            return false;
        }
    }

    public void SetActiveBuildingSO(BuildingSO buildingSO) {
        if (buildingSO != null && !buildingSO.canBePlaced) {
            Debug.LogWarning($"Building {buildingSO.name} aren't allowed to be placed!");

            return;
        }

        activeBuildingSO = buildingSO;

        if (activeBuildingSO) {
            OnBuildModeActive?.Invoke(this, new OnBuildModeActiveEventArgs {
                activeBuildingSO = activeBuildingSO
            });
        } else {
            OnBuildModeInactive?.Invoke(this, EventArgs.Empty);
        }

    }

    public BuildingSO GetActiveBuildingSO() {
        return activeBuildingSO;
    }

    public Building GetHQBuilding() {
        return hqBuilding;
    }

    public bool IsBuildModeActive() {
        return activeBuildingSO != null;
    }

    public bool IsEnforceHarvesterMustNearNodeRule() {
        return enforceHarvesterMustNearNodeRule;
    }

    public void DisableBuildMode() {
        if (IsBuildModeActive()) {
            SetActiveBuildingSO(null);

            OnDisableBuildMode?.Invoke(this, EventArgs.Empty);
        }
    }

    public bool IsActiveBuildingHarvestable() {
        return activeBuildingSO != null && activeBuildingSO.canGenerateResource;
    }

    public ResourceGeneratorData GetActiveBuildingResourceGeneratorData() {
        if (IsActiveBuildingHarvestable()) {
            return activeBuildingSO.resourceGeneratorData;
        } else {
            return null;
        }
    }

    public List<ResourceGenerator> GetCurrentResourceGeneratorList() {
        return currentResourceGeneratorList;
    }

    private static string GetPlacementErrorMessage(BuildingPlacementError error) {
        return error switch {
            BuildingPlacementError.NoAciveBuilding => "No currently active building!",
            BuildingPlacementError.CannotBePlaced => "This building cannot be placed!",
            BuildingPlacementError.AreaNotClear => "Area is not clear!",
            BuildingPlacementError.TooCloseToSameBuilding => "Too close to another building of the same type!",
            BuildingPlacementError.TooFarFromAnotherBuilding => "Too far from any other building!",
            BuildingPlacementError.HarvesterMustNearResourceNode => "No resource node nearby!",
            _ => throw new ArgumentOutOfRangeException(nameof(error))
        };
    }
}
