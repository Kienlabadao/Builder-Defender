using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(GridLayoutGroup))]
[RequireComponent(typeof(LayoutElement))]
public class TooltipResourceListElementUI : MonoBehaviour {
    [SerializeField] private TooltipResourceListElementSingleUI resourceTemplate;

    private GridLayoutGroup gridLayoutGroup;
    private LayoutElement layoutElement;

    private void Awake() {
        gridLayoutGroup = GetComponent<GridLayoutGroup>();
        layoutElement = GetComponent<LayoutElement>();
    }

    private void Start() {
        resourceTemplate.gameObject.SetActive(false);
    }

    private void SetResourceList(ResourceAmountData[] resourceAmountDataArray, float maxWidth) {
        ClearAllChilds();

        foreach (ResourceAmountData resourceAmountData in resourceAmountDataArray) {
            TooltipResourceListElementSingleUI tooltipResourceCostSingleUI = Instantiate(resourceTemplate, transform);

            tooltipResourceCostSingleUI.gameObject.SetActive(true);
            tooltipResourceCostSingleUI.SetResourceSO(resourceAmountData.resourceSO);
            tooltipResourceCostSingleUI.SetAmount(resourceAmountData.amount);
        }

        SetPreferredWidth(maxWidth);
    }

    private void SetPreferredWidth(float maxWidth) {
        float preferredWidth = UtilsClass.GetGridLayoutGroupPreferredAxisLength(
            UtilsClass.GetGridLayoutGroupActiveChildCount(gridLayoutGroup),
            maxWidth,
            gridLayoutGroup.cellSize.x,
            gridLayoutGroup.spacing.x,
            gridLayoutGroup.padding.horizontal
        );

        layoutElement.preferredWidth = preferredWidth;
    }

    private void ClearAllChilds() {
        foreach (Transform child in transform) {
            if (child != resourceTemplate.transform) {
                child.gameObject.SetActive(false);

                Destroy(child.gameObject);
            }
        }
    }

    public void Show(ResourceAmountData[] resourceAmountDataArray, float maxWidth) {
        SetResourceList(resourceAmountDataArray, maxWidth);

        gameObject.SetActive(true);
    }

    public void Hide() {
        ClearAllChilds();

        gameObject.SetActive(false);
    }

    public void SetGridLayoutGroupOneRowConstraint() {
        gridLayoutGroup.constraint = GridLayoutGroup.Constraint.FixedRowCount;
        gridLayoutGroup.constraintCount = 1;
    }

    public void SetGridLayoutGroupFlexibleConstraint() {
        gridLayoutGroup.constraint = GridLayoutGroup.Constraint.Flexible;
    }
}
