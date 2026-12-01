using UnityEngine;

[RequireComponent(typeof(Building))]
[RequireComponent(typeof(TargetingSystem))]
public class DefenseBuilding : MonoBehaviour, IRequiresTargetSystem {
    [SerializeField] private Transform projectileSpawnPosition;

    private TargetingSystem targetingSystem;
    private DefenseBuildingData defenseBuildingData;
    private Enemy targetEnemy;
    private int targetSpawnID;
    private float attackTimer;

    private void Awake() {
        targetingSystem = GetComponent<TargetingSystem>();
        defenseBuildingData = GetComponent<Building>().GetBuildingSO().defenseBuildingData;
    }

    private void Update() {
        HandleTargeting();
        HandleShooting();
    }

    private void HandleTargeting() {
        Enemy newTarget = targetingSystem.GetCurrentTarget() as Enemy;

        // 1. If there is no valid target, clear the reference and ID
        if (newTarget == null || !newTarget.gameObject.activeInHierarchy) {
            targetEnemy = null;
            targetSpawnID = -1; // Assuming valid SpawnIDs are >= 0
            return;
        }

        // 2. If we acquired a brand new target (or a recycled instance with a new ID)
        if (newTarget != targetEnemy || newTarget.GetSpawnID() != targetSpawnID) {
            targetEnemy = newTarget;
            targetSpawnID = targetEnemy.GetSpawnID();
            attackTimer = defenseBuildingData.attackSpeed; // Or 0f if you want an instant first shot
        }
    }

    private bool IsTargetValid() {
        return targetEnemy != null
            && targetEnemy.gameObject.activeInHierarchy
            && targetEnemy.GetSpawnID() == targetSpawnID
            && (targetEnemy.transform.position - transform.position).sqrMagnitude
                <= defenseBuildingData.range * defenseBuildingData.range;
    }

    private void HandleShooting() {
        if (IsTargetValid()) {
            attackTimer -= Time.deltaTime;

            if (attackTimer <= 0f) {
                attackTimer = defenseBuildingData.attackSpeed;

                ProjectileSpawnManager.Instance.SpawnProjectile(
                    defenseBuildingData.projectileSO,
                    projectileSpawnPosition.position,
                    targetEnemy,
                    defenseBuildingData.baseDamage
                );
            }
        } else {
            targetEnemy = null;
            targetSpawnID = -1;
        }
    }

    public Transform GetTargetSearchOrigin() {
        return transform;
    }

    public float GetMaxRange() {
        return defenseBuildingData.range;
    }

    public TargetType GetTargetType() {
        return TargetType.Enemy;
    }

    public float GetTargetScanInterval() {
        return defenseBuildingData.lookForTargetTimerMax;
    }
}
