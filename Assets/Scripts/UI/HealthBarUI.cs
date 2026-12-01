using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour {
    [SerializeField] private HealthSystem healthSystem;
    [SerializeField] private Image fillImage;
    [SerializeField] private Transform separatorContainer;
    [SerializeField] private Transform separatorTemplate;
    [SerializeField] private Transform spacerTemplate;
    [SerializeField] private bool useHealthBarSeparator = true;
    [SerializeField] private float healthAmountPerSeparator = 10f;

    private void Awake() {
        healthSystem.OnDamaged += HealthSystem_OnDamaged;
        healthSystem.OnHealed += HealthSystem_OnHealed;
        healthSystem.OnReset += HealthSystem_OnReset;
    }

    private void Start() {
        separatorTemplate.gameObject.SetActive(false);
        spacerTemplate.gameObject.SetActive(false);
    }

    private void OnDestroy() {
        healthSystem.OnDamaged -= HealthSystem_OnDamaged;
        healthSystem.OnHealed -= HealthSystem_OnHealed;
        healthSystem.OnReset -= HealthSystem_OnReset;
    }

    private void HealthSystem_OnReset(object sender, System.EventArgs e) {
        UpdateBar();

        if (useHealthBarSeparator) {
            ConstructBarSeparator();
        }
    }

    private void HealthSystem_OnDamaged(object sender, System.EventArgs e) {
        UpdateBar();
    }

    private void HealthSystem_OnHealed(object sender, System.EventArgs e) {
        UpdateBar();
    }

    private void ConstructBarSeparator() {
        float healthAmountMax = healthSystem.GetHealthAmountMax();
        int healthBarSeparatorCount = Mathf.FloorToInt(healthAmountMax / healthAmountPerSeparator) - 1;

        foreach (Transform child in separatorContainer) {
            if (child != spacerTemplate && child != separatorTemplate) {
                Destroy(child.gameObject);
            }
        }

        for (int i = 0; i < healthBarSeparatorCount; i++) {
            Transform spacerTransform = Instantiate(spacerTemplate, separatorContainer);
            Transform separatorTransform = Instantiate(separatorTemplate, separatorContainer);

            spacerTransform.gameObject.SetActive(true);
            separatorTransform.gameObject.SetActive(true);
        }

        if (healthBarSeparatorCount > 0) {
            Transform spacerTransform = Instantiate(spacerTemplate, separatorContainer);

            spacerTransform.gameObject.SetActive(true);
        }
    }

    private void UpdateBar() {
        fillImage.fillAmount = healthSystem.GetHealthAmountNormalized();

        UpdateHealthBarVisibility();
    }

    private void UpdateHealthBarVisibility() {
        if (healthSystem.IsFullHealth() || healthSystem.IsDead()) {
            Hide();
        } else {
            Show();
        }
    }

    private void Show() {
        gameObject.SetActive(true);
    }

    private void Hide() {
        gameObject.SetActive(false);
    }
}
