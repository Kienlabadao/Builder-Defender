using UnityEngine;
using UnityEngine.UI;

public class BuildingUI : MonoBehaviour {
    [SerializeField] private Building building;
    [SerializeField] private ResourceGeneratorUI resourceGeneratorUI;
    [SerializeField] private Button buildingDemolishButton;
    [SerializeField] private BuildingRepairButtonUI buildingRepairButton;

    private bool canGenerateResource = false;
    private bool isSelected = false;

    private void Awake() {
        if (building.CanBeDemolished()) {
            buildingDemolishButton.onClick.AddListener(() => {
                Destroy(building.gameObject);

                ResourceManager.Instance.RefundBuilding(building.GetBuildingSO());
            });
        }

        canGenerateResource = building.CanGenerateResource();

        building.OnBuildingHovered += Building_OnBuildingHovered;
        building.OnBuildingUnhovered += Building_OnBuildingUnhovered;
        building.OnBuildingSelected += Building_OnBuildingSelected;
        building.OnBuildingDeselected += Building_OnBuildingDeselected;
        building.OnDamaged += Building_OnDamaged;
        building.OnHealed += Building_OnHealed;
    }

    private void Start() {
        buildingRepairButton.SetBuilding(building);

        HideBuildingDemolishButton();
        buildingRepairButton.Hide();

        if (canGenerateResource) {
            resourceGeneratorUI.Hide();
        }
    }

    private void OnDestroy() {
        building.OnBuildingHovered -= Building_OnBuildingHovered;
        building.OnBuildingUnhovered -= Building_OnBuildingUnhovered;
        building.OnBuildingSelected -= Building_OnBuildingSelected;
        building.OnBuildingDeselected -= Building_OnBuildingDeselected;
        building.OnDamaged -= Building_OnDamaged;
        building.OnHealed -= Building_OnHealed;
    }

    private void Building_OnBuildingUnhovered(object sender, System.EventArgs e) {
        if (!isSelected) {
            if (canGenerateResource) {
                resourceGeneratorUI.Hide();
            }
        }
    }

    private void Building_OnBuildingHovered(object sender, System.EventArgs e) {
        if (!isSelected) {
            if (canGenerateResource) {
                resourceGeneratorUI.Show();
            }
        }
    }

    private void Building_OnHealed(object sender, System.EventArgs e) {
        if (isSelected) {
            UpdateBuildingRepairButtonVisibility();
        }
    }

    private void Building_OnDamaged(object sender, System.EventArgs e) {
        if (isSelected) {
            UpdateBuildingRepairButtonVisibility();
        }
    }

    private void Building_OnBuildingDeselected(object sender, System.EventArgs e) {
        isSelected = false;

        HideBuildingDemolishButton();
        buildingRepairButton.Hide();

        if (canGenerateResource) {
            resourceGeneratorUI.Hide();
        }
    }

    private void Building_OnBuildingSelected(object sender, System.EventArgs e) {
        isSelected = true;

        UpdateBuildingDemolishButtonVisibility();
        UpdateBuildingRepairButtonVisibility();

        if (canGenerateResource) {
            resourceGeneratorUI.Show();
        }
    }

    private void UpdateBuildingDemolishButtonVisibility() {
        if (building.CanBeDemolished()) {
            ShowBuildingDemolishButton();
        } else {
            HideBuildingDemolishButton();
        }
    }

    private void UpdateBuildingRepairButtonVisibility() {
        if (building.CanRepair()) {
            buildingRepairButton.Show();
        } else {
            buildingRepairButton.Hide();
        }
    }

    private void ShowBuildingDemolishButton() {
        buildingDemolishButton.gameObject.SetActive(true);
    }

    private void HideBuildingDemolishButton() {
        buildingDemolishButton.gameObject.SetActive(false);
    }
}
