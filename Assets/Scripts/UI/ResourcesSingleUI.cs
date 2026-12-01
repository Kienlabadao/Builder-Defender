using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(MouseEnterExitEvents))]
public class ResourcesSingleUI : MonoBehaviour {
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI amountText;

    private ResourceSO resourceSO;
    private MouseEnterExitEvents mouseEnterExitEvents;

    private void Awake() {
        mouseEnterExitEvents = GetComponent<MouseEnterExitEvents>();

        mouseEnterExitEvents.OnMouseEnter += MouseEnterExitEvents_OnMouseEnter;
        mouseEnterExitEvents.OnMouseExit += MouseEnterExitEvents_OnMouseExit;
    }

    private void OnDestroy() {
        mouseEnterExitEvents.OnMouseEnter -= MouseEnterExitEvents_OnMouseEnter;
        mouseEnterExitEvents.OnMouseExit -= MouseEnterExitEvents_OnMouseExit;
    }

    private void MouseEnterExitEvents_OnMouseExit(object sender, EventArgs e) {
        TooltipUI.Instance.Hide();
    }

    private void MouseEnterExitEvents_OnMouseEnter(object sender, EventArgs e) {
        TooltipUI.Instance.ShowResourceDetailToolTip(resourceSO);
    }

    public void SetResourceSO(ResourceSO resourceSO) {
        this.resourceSO = resourceSO;

        iconImage.sprite = resourceSO.sprite;
    }

    public void SetAmount(int amount) {
        amountText.text = amount.ToString();
    }
}
