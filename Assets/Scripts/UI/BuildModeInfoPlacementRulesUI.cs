using System;
using System.Collections.Generic;
using UnityEngine;

public class BuildModeInfoPlacementRulesUI : MonoBehaviour {
    private class PlacementRuleInfo {
        public BuildModeInfoPlacementRuleSingleUI placementRuleUI;
        public bool enabled;
    }

    [SerializeField] private BuildModeInfoPlacementRuleSingleUI placementRuleTemplate;

    private Dictionary<BuildingManager.BuildingPlacementError, PlacementRuleInfo> placementRuleTransformDictionary;

    private void Awake() {
        placementRuleTransformDictionary = new Dictionary<BuildingManager.BuildingPlacementError, PlacementRuleInfo>();

        foreach (
            BuildingManager.BuildingPlacementError buildingPlacementError
            in Enum.GetValues(typeof(BuildingManager.BuildingPlacementError))
        ) {
            if (TryGetPlacementRuleText(buildingPlacementError, out string ruleText)) {
                BuildModeInfoPlacementRuleSingleUI placementRuleUI = Instantiate(placementRuleTemplate, transform);

                placementRuleUI.SetRuleText(ruleText);
                placementRuleUI.gameObject.SetActive(true);

                placementRuleTransformDictionary[buildingPlacementError] = new PlacementRuleInfo {
                    placementRuleUI = placementRuleUI,
                    enabled = true
                };
            }
        }
    }

    private void Start() {
        BuildingGhost.Instance.OnInvalidPlacementPosition += BuildingGhost_OnInvalidPlacementPosition;
        BuildingGhost.Instance.OnValidPlacementPosition += BuildingGhost_OnValidPlacementPosition;

        placementRuleTemplate.gameObject.SetActive(false);

        Hide();
    }

    private void OnDestroy() {
        BuildingGhost.Instance.OnInvalidPlacementPosition -= BuildingGhost_OnInvalidPlacementPosition;
        BuildingGhost.Instance.OnValidPlacementPosition -= BuildingGhost_OnValidPlacementPosition;
    }

    private void BuildingGhost_OnValidPlacementPosition(object sender, System.EventArgs e) {
        foreach (PlacementRuleInfo placementRule in placementRuleTransformDictionary.Values) {
            placementRule.placementRuleUI.SetValidVisual();
        }
    }

    private void BuildingGhost_OnInvalidPlacementPosition(
        object sender,
        BuildingGhost.OnInvalidPlacementPositionEventArgs e
    ) {
        foreach (
            KeyValuePair<BuildingManager.BuildingPlacementError, PlacementRuleInfo> placementRule
            in placementRuleTransformDictionary
        ) {
            if (e.buildingPlacementErrorList.Contains(placementRule.Key)) {
                placementRule.Value.placementRuleUI.SetInvalidVisual();
            } else {
                placementRule.Value.placementRuleUI.SetValidVisual();
            }
        }
    }

    private bool TryGetPlacementRuleText(
        BuildingManager.BuildingPlacementError buildingPlacementError,
        out string ruleText
    ) {
        ruleText = buildingPlacementError switch {
            BuildingManager.BuildingPlacementError.NoAciveBuilding => null,
            BuildingManager.BuildingPlacementError.CannotBePlaced => null,
            BuildingManager.BuildingPlacementError.AreaNotClear => "No overlapping objects",
            BuildingManager.BuildingPlacementError.TooCloseToSameBuilding => "Minimum distance from same-type buildings",
            BuildingManager.BuildingPlacementError.TooFarFromAnotherBuilding => "Maximum distance from another building",
            BuildingManager.BuildingPlacementError.HarvesterMustNearResourceNode => "Must near a resource node",
            _ => throw new ArgumentOutOfRangeException(nameof(buildingPlacementError))
        };

        return ruleText != null;
    }

    public void Show(BuildingSO buildingSO) {
        gameObject.SetActive(true);

        foreach (
            KeyValuePair<BuildingManager.BuildingPlacementError, PlacementRuleInfo> placementRule
            in placementRuleTransformDictionary
        ) {
            placementRule.Value.placementRuleUI.SetInvalidVisual();

            if (!BuildingManager.Instance.IsEnforceHarvesterMustNearNodeRule() || !buildingSO.canGenerateResource) {
                if (placementRule.Key == BuildingManager.BuildingPlacementError.HarvesterMustNearResourceNode) {
                    placementRule.Value.placementRuleUI.Hide();
                    placementRule.Value.enabled = false;

                    continue;
                }
            }

            placementRule.Value.placementRuleUI.Show();
            placementRule.Value.enabled = false;
        }
    }

    public void Hide() {
        gameObject.SetActive(false);
    }
}
