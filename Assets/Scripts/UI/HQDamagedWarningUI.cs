using UnityEngine;

public class HQDamagedWarningUI : MonoBehaviour {
    private void Start() {
        BuildingManager.Instance.OnHQDamagedWarningEnabled += BuildingManager_OnHQDamagedWarningEnabled;
        BuildingManager.Instance.OnHQDamagedWarningDisabled += BuildingManager_OnHQDamagedWarningDisabled;

        Hide();
    }

    private void OnDestroy() {
        BuildingManager.Instance.OnHQDamagedWarningEnabled -= BuildingManager_OnHQDamagedWarningEnabled;
        BuildingManager.Instance.OnHQDamagedWarningDisabled -= BuildingManager_OnHQDamagedWarningDisabled;
    }

    private void BuildingManager_OnHQDamagedWarningDisabled(object sender, System.EventArgs e) {
        Hide();
    }

    private void BuildingManager_OnHQDamagedWarningEnabled(object sender, System.EventArgs e) {
        Show();
    }

    private void Show() {
        gameObject.SetActive(true);
    }

    public void Hide() {
        gameObject.SetActive(false);
    }
}
