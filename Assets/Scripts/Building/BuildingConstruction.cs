using System;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class BuildingConstruction : MonoBehaviour {
    private BoxCollider2D boxCollider2D;
    private BuildingSO buildingSO;
    private float constructionTimerMax;
    private float constructionTimer;
    private Action<Building> onSpawnedBuildingAction;
    private Action<Building> onDestroyedBuildingAction;

    private void Awake() {
        boxCollider2D = GetComponent<BoxCollider2D>();
    }

    private void Start() {
        ParticleSpawnManager.Instance.SpawnParticle(
            ParticleSpawnManager.Particle.BuildingPlaced,
            transform.position
        );
    }

    private void Update() {
        constructionTimer -= Time.deltaTime;

        if (constructionTimer <= 0f) {
            Building building = Building.SpawnBuilding(
                buildingSO,
                transform.position,
                onDestroyedBuildingAction,
                transform.parent
            );

            onSpawnedBuildingAction?.Invoke(building);

            SoundManager.Instance.PlaySound(SoundManager.Sound.BuildingPlaced);
            ParticleSpawnManager.Instance.SpawnParticle(
                ParticleSpawnManager.Particle.BuildingPlaced,
                transform.position
            );

            Destroy(gameObject);
        }
    }

    private void SetBuildingSO(BuildingSO buildingSO) {
        this.buildingSO = buildingSO;

        this.constructionTimerMax = buildingSO.constructionTimerMax;
        constructionTimer = constructionTimerMax;

        BoxCollider2D buildingBoxCollider2D = buildingSO.prefab.GetComponent<BoxCollider2D>();

        boxCollider2D.offset = buildingBoxCollider2D.offset;
        boxCollider2D.size = buildingBoxCollider2D.size;
    }

    public float GetContructionTimerNormalized() {
        return constructionTimer / constructionTimerMax;
    }

    public BuildingSO GetBuildingSO() {
        return buildingSO;
    }

    public static BuildingConstruction SpawnBuildingConstruction(
        Vector3 position,
        BuildingSO buildingSO,
        Action<Building> onSpawnedBuildingAction,
        Action<Building> onDestroyedBuildingAction,
        Transform parent = null
    ) {
        BuildingConstruction buildingConstruction = Instantiate(
            SpawnDatabase.GetSpawnDatabaseSO().buildingConstructionPrefab,
            position,
            Quaternion.identity,
            parent
        );

        buildingConstruction.SetBuildingSO(buildingSO);
        buildingConstruction.onSpawnedBuildingAction = onSpawnedBuildingAction;
        buildingConstruction.onDestroyedBuildingAction = onDestroyedBuildingAction;

        return buildingConstruction;
    }
}
