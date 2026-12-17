using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[AutoStaticsCleanup]
public partial class ParticleSpawnManager : MonoBehaviour {
    public static ParticleSpawnManager Instance { get; private set; }

    public enum Particle {
        BuildingPlaced,
        BuildingDestroyed,
        HQBuildingDestroyed,
        EnemyDie,
    }

    [SerializeField] private ParticleSystem enemyDieParticle;
    [SerializeField] private ParticleSystem buildingPlacedParticle;
    [SerializeField] private ParticleSystem buildingDestroyedParticle;
    [SerializeField] private ParticleSystem hqBuildingDestroyedParticle;

    private void Awake() {
        if (Instance != null && Instance != this) {
            Debug.LogError("There is more than one ParticleSpawnManager instance!");
        }
        Instance = this;
    }

    private void SpawnParticle(ParticleSystem particleSystem, Vector3 position) {
        Instantiate(particleSystem, position, Quaternion.identity, transform);
    }

    public void SpawnParticle(Particle particle, Vector3 position) {
        ParticleSystem particleSystem = particle switch {
            Particle.BuildingPlaced => buildingPlacedParticle,
            Particle.BuildingDestroyed => buildingDestroyedParticle,
            Particle.HQBuildingDestroyed => hqBuildingDestroyedParticle,
            Particle.EnemyDie => enemyDieParticle,
            _ => throw new ArgumentOutOfRangeException(nameof(particle)),
        };

        SpawnParticle(particleSystem, position);
    }
}
