using UnityEngine;

[RequireComponent(typeof(Animator))]
public class HQBuildingAnimator : MonoBehaviour {
    private const string COLLAPSING = "Collapsing";

    [SerializeField] private HQBuilding hqBuilding;

    private Animator animator;

    private void Awake() {
        animator = GetComponent<Animator>();

        hqBuilding.OnStateChanged += HQBuilding_OnStateChanged;
    }

    private void OnDestroy() {
        hqBuilding.OnStateChanged -= HQBuilding_OnStateChanged;
    }

    private void HQBuilding_OnStateChanged(object sender, System.EventArgs e) {
        if (hqBuilding.IsCollapsing()) {
            animator.SetTrigger(COLLAPSING);
        }
    }
}
