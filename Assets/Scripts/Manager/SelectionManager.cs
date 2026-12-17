using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.EventSystems;

[AutoStaticsCleanup]
public partial class SelectionManager : MonoBehaviour {
    public static SelectionManager Instance { get; private set; }

    [SerializeField] private LayerMask selectionLayerMask;

    private ISelectable hoveredObject = null;
    private ISelectable selectedObject = null;
    private bool isInteractInputRecieved = false;
    private bool isSelectionEnabled;

    private void Awake() {
        if (Instance != null && Instance != this) {
            Debug.LogError("There is more than one SelectionManager instance!");
        }
        Instance = this;
    }

    private void Start() {
        GameInputManager.Instance.OnInteractAction += GameInputManager_OnInteractAction;
        BuildingManager.Instance.OnBuildModeActive += BuildingManager_OnBuildModeActive;
        GameManager.Instance.OnStateChanged += GameManager_OnStateChanged;
        GameManager.Instance.OnGamePaused += GameManager_OnGamePaused;
        GameManager.Instance.OnGameUnpaused += GameManager_OnGameUnpaused;

        SetSelectionEnabled(GameManager.Instance.IsGamePlaying());
    }

    private void Update() {
        if (isSelectionEnabled) {
            HandleHovering();

            if (isInteractInputRecieved) {
                isInteractInputRecieved = false;

                if (!EventSystem.current.IsPointerOverGameObject()) {
                    HandleHovering();
                    HandleSelection();
                }
            }
        }
    }

    private void OnDestroy() {
        GameInputManager.Instance.OnInteractAction -= GameInputManager_OnInteractAction;
        BuildingManager.Instance.OnBuildModeActive -= BuildingManager_OnBuildModeActive;
        GameManager.Instance.OnStateChanged -= GameManager_OnStateChanged;
        GameManager.Instance.OnGamePaused -= GameManager_OnGamePaused;
        GameManager.Instance.OnGameUnpaused -= GameManager_OnGameUnpaused;
    }

    private void GameManager_OnGameUnpaused(object sender, EventArgs e) {
        SetSelectionEnabled(GameManager.Instance.IsGamePlaying());
    }

    private void GameManager_OnGamePaused(object sender, EventArgs e) {
        SetSelectionEnabled(false);
    }

    private void GameManager_OnStateChanged(object sender, EventArgs e) {
        SetSelectionEnabled(GameManager.Instance.IsGamePlaying());
    }

    private void BuildingManager_OnBuildModeActive(object sender, BuildingManager.OnBuildModeActiveEventArgs e) {
        SetHoveredObject(null);
        HandleSelection();
    }

    private void GameInputManager_OnInteractAction(object sender, EventArgs e) {
        isInteractInputRecieved = true;
    }

    private void SetSelectionEnabled(bool enabled) {
        isSelectionEnabled = enabled;

        if (!isSelectionEnabled) {
            SetHoveredObject(null);
            HandleSelection();
        }
    }

    private void HandleHovering() {
        if (isSelectionEnabled && !BuildingManager.Instance.IsBuildModeActive()) {
            Collider2D collider2D = Physics2D.OverlapPoint(
                UtilsClass.GetMouseWorldPosition(),
                selectionLayerMask
            );

            if (collider2D != null) {
                SetHoveredObject(collider2D.GetComponentInParent<ISelectable>());
            } else {
                SetHoveredObject(null);
            }
        } else {
            SetHoveredObject(null);
        }
    }

    private void SetHoveredObject(ISelectable hoveredObject) {
        if (hoveredObject != null) {
            if (this.hoveredObject == null) {
                this.hoveredObject = hoveredObject;

                this.hoveredObject.Hover();
            } else {
                if (this.hoveredObject != hoveredObject) {
                    this.hoveredObject.Unhover();

                    this.hoveredObject = hoveredObject;

                    this.hoveredObject.Hover();
                }
            }
        } else {
            this.hoveredObject?.Unhover();

            this.hoveredObject = null;
        }
    }

    private void HandleSelection() {
        if (hoveredObject != null) {
            if (selectedObject == null) {
                selectedObject = hoveredObject;

                selectedObject.Select();
            } else {
                if (selectedObject != hoveredObject) {
                    selectedObject.Deselect();

                    selectedObject = hoveredObject;

                    selectedObject.Select();
                }
            }
        } else {
            selectedObject?.Deselect();

            selectedObject = null;
        }
    }
}
