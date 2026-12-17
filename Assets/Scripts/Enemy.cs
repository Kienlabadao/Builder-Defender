using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[AutoStaticsCleanup]
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(HealthSystem))]
[RequireComponent(typeof(TargetingSystem))]
public partial class Enemy : MonoBehaviour, IHasHealth, IDamageable, ITargetable, IRequiresTargetSystem {
    private static int nextSpawnId;

    private const float TARGET_MAX_RADIUS = 10f;

    public event EventHandler OnInitializeCompleted;
    public event EventHandler OnDamaged;
    public event EventHandler OnAttack;
    public event EventHandler OnDied;

    [SerializeField] private EnemySO enemySO;

    private int spawnId;
    private float healthMultiplier = 1f;
    private float speedMultiplier = 1f;
    private float damageMultiplier = 1f;
    private HealthSystem healthSystem;
    private TargetingSystem targetingSystem;
    private Rigidbody2D rigidbody2D;
    private Transform targetTransform;
    private Action onDieAction;
    private bool isInitialized = false;

    private void Awake() {
        rigidbody2D = GetComponent<Rigidbody2D>();
        healthSystem = GetComponent<HealthSystem>();
        targetingSystem = GetComponent<TargetingSystem>();

        healthSystem.OnDied += HealthSystem_OnDied;
        healthSystem.OnDamaged += HealthSystem_OnDamaged;
    }

    private void Start() {
        SetDefaultTarget();
    }

    private void Update() {
        if (isInitialized) {
            HandleTargeting();
        }
    }

    private void FixedUpdate() {
        if (isInitialized) {
            HandleMovement();
        }
    }

    private void OnDisable() {
        onDieAction = null;
        isInitialized = false;
    }

    private void OnDestroy() {
        healthSystem.OnDied -= HealthSystem_OnDied;
        healthSystem.OnDamaged -= HealthSystem_OnDamaged;
    }

    private void OnCollisionEnter2D(Collision2D collision2D) {
        if (collision2D.gameObject.TryGetComponent(out Building building)) {
            OnAttack?.Invoke(this, EventArgs.Empty);

            building.Damage(GetDamageAmount());

            DestroySelf();
        }
    }

    private void HealthSystem_OnDied(object sender, EventArgs e) {
        OnDied?.Invoke(this, EventArgs.Empty);

        DestroySelf();
    }

    private void HealthSystem_OnDamaged(object sender, EventArgs e) {
        OnDamaged?.Invoke(this, EventArgs.Empty);
    }

    private void HandleMovement() {
        if (targetTransform != null) {
            Vector3 moveDir = (targetTransform.position - transform.position).normalized;

            rigidbody2D.linearVelocity = GetMoveSpeed() * moveDir;
        } else {
            rigidbody2D.linearVelocity = Vector2.zero;
        }
    }

    private void HandleTargeting() {
        if (targetingSystem.GetCurrentTarget() is Building building && building != null) {
            targetTransform = building.transform;
        } else {
            SetDefaultTarget();
        }
    }

    private void SetDefaultTarget() {
        Building hqBuilding = BuildingManager.Instance.GetHQBuilding();

        if (hqBuilding != null) {
            targetTransform = hqBuilding.transform;
        }
    }

    private void DestroySelf() {
        Action action = onDieAction;

        onDieAction = null;
        isInitialized = false;

        action?.Invoke();
    }

    public void Initialize(
        Vector3 position,
        Action onDieAction,
        float healthMultiplier = 1f,
        float damageMultiplier = 1f,
        float speedMultiplier = 1f
    ) {
        transform.position = position;
        this.onDieAction = onDieAction;
        this.healthMultiplier = healthMultiplier;
        this.damageMultiplier = damageMultiplier;
        this.speedMultiplier = speedMultiplier;
        spawnId = ++nextSpawnId;

        healthSystem.SetHealthAmountMax();
        healthSystem.ResetHealthSystem();
        targetingSystem.ResetTargetingSystem();

        OnInitializeCompleted?.Invoke(this, EventArgs.Empty);
        isInitialized = true;
    }

    public float GetHealthAmountMax() {
        return enemySO.healthAmountMax * healthMultiplier;
    }

    public float GetHealthAmount() {
        return healthSystem.GetHealthAmount();
    }

    public float GetMissingHealthAmount() {
        return GetHealthAmountMax() - GetHealthAmount();
    }

    public bool IsFullHealth() {
        return healthSystem.IsFullHealth();
    }

    public float GetDamageAmount() {
        return enemySO.damage * damageMultiplier;
    }

    public float GetMoveSpeed() {
        return enemySO.moveSpeed * speedMultiplier;
    }

    public void Damage(float damageAmount) {
        healthSystem.Damage(damageAmount);
    }

    public Vector3 GetTargetPosition() {
        return transform.position;
    }

    public Transform GetTargetSearchOrigin() {
        return transform;
    }

    public float GetMaxRange() {
        return TARGET_MAX_RADIUS;
    }

    public TargetType GetTargetType() {
        return TargetType.Building;
    }

    public float GetTargetScanInterval() {
        return enemySO.lookForTargetTimerMax;
    }

    public int GetSpawnID() {
        return spawnId;
    }
}
