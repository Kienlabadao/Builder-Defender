using System.Collections.Generic;
using UnityEngine;

public class BuildingTypeSelectUI : MonoBehaviour {
    [SerializeField] private BuildingListSO buildingListSO;
    [SerializeField] private BuildingTypeSelectButtonSingleUI buttonTemplate;

    private BuildingTypeSelectButtonSingleUI arrowButton;
    private Dictionary<BuildingSO, BuildingTypeSelectButtonSingleUI> buildingTypeButtonDictionary;

    private void Awake() {
        buildingTypeButtonDictionary = new Dictionary<BuildingSO, BuildingTypeSelectButtonSingleUI>();

        arrowButton = InstantiateButtonTransform(null);

        foreach (BuildingSO buildingSO in buildingListSO.buildingSOArray) {
            if (buildingSO.canBePlaced) {
                buildingTypeButtonDictionary[buildingSO] = InstantiateButtonTransform(buildingSO);
            }
        }
    }

    private void Start() {
        BuildingManager.Instance.OnDisableBuildMode += BuildingManager_OnDisableBuildMode;

        UpdateActiveBuildingTypeButton(BuildingManager.Instance.GetActiveBuildingSO());

        buttonTemplate.gameObject.SetActive(false);
    }

    private void OnDisable() {
        BuildingManager.Instance.OnDisableBuildMode -= BuildingManager_OnDisableBuildMode;
    }

    private void BuildingManager_OnDisableBuildMode(object sender, System.EventArgs e) {
        UpdateActiveBuildingTypeButton(null);
    }

    private BuildingTypeSelectButtonSingleUI InstantiateButtonTransform(BuildingSO buildingSO) {
        BuildingTypeSelectButtonSingleUI buildingTypeSelectSingleUI = Instantiate(buttonTemplate, transform);

        buildingTypeSelectSingleUI.gameObject.SetActive(true);

        buildingTypeSelectSingleUI.SetButtonOnClickAction(() => {
            BuildingManager.Instance.SetActiveBuildingSO(buildingSO);

            UpdateActiveBuildingTypeButton(buildingSO);
        });

        if (buildingSO != null) {
            buildingTypeSelectSingleUI.SetBuildingSO(buildingSO);
            buildingTypeSelectSingleUI.SetOnMouseEnterAction(() => {
                TooltipUI.Instance.ShowBuildingTypeSelectToolTip(
                    buildingSO.buildingName,
                    buildingSO.constructionResourceCostArray
                );
            });
            buildingTypeSelectSingleUI.SetOnMouseExitAction(() => {
                TooltipUI.Instance.Hide();
            });
        } else {
            buildingTypeSelectSingleUI.SetArrowButton();
        }

        return buildingTypeSelectSingleUI;
    }

    private void UpdateActiveBuildingTypeButton(BuildingSO activeBuildingSO) {
        foreach (BuildingSO buildingSO in buildingTypeButtonDictionary.Keys) {
            buildingTypeButtonDictionary[buildingSO].SetSelected(buildingSO == activeBuildingSO);
        }

        arrowButton.GetComponent<BuildingTypeSelectButtonSingleUI>().SetSelected(activeBuildingSO == null);
    }

    public void Hide() {
        gameObject.SetActive(false);
    }
}
