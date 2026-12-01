using UnityEngine;

public class EnemyVisual : MonoBehaviour {
    [SerializeField] private Enemy enemy;
    [SerializeField] private TrailRenderer trailRenderer;
    [SerializeField] private float enemyAttackShakeIntensity = 7f;
    [SerializeField] private float enemyAttackShakeDuration = .15f;
    [SerializeField, Range(0f, ChromaticAberrationEffect.MAX_INTENSITY)]
    private float enemyAttackChromaticAberrationEffectIntensity = .5f;

    private void OnValidate() {
        enemyAttackChromaticAberrationEffectIntensity = Mathf.Clamp(
            enemyAttackChromaticAberrationEffectIntensity,
            0f,
            ChromaticAberrationEffect.MAX_INTENSITY
        );
    }

    private void Awake() {
        enemy.OnAttack += Enemy_OnAttack;
        enemy.OnDied += Enemy_OnDied;
        enemy.OnDamaged += Enemy_OnDamaged;
    }

    private void OnDestroy() {
        enemy.OnAttack -= Enemy_OnAttack;
        enemy.OnDied -= Enemy_OnDied;
        enemy.OnDamaged += Enemy_OnDamaged;
    }

    private void Enemy_OnDamaged(object sender, System.EventArgs e) {
        SoundManager.Instance.PlaySound(SoundManager.Sound.EnemyHit);
    }

    private void Enemy_OnDied(object sender, System.EventArgs e) {
        ParticleSpawnManager.Instance.SpawnParticle(ParticleSpawnManager.Particle.EnemyDie, transform.position);

        SoundManager.Instance.PlaySound(SoundManager.Sound.EnemyDie);
    }

    private void Enemy_OnAttack(object sender, System.EventArgs e) {
        CameraHandler.Instance.ShakeCamera(enemyAttackShakeIntensity, enemyAttackShakeDuration);

        ChromaticAberrationEffect.Instance.StartEffect(enemyAttackChromaticAberrationEffectIntensity);

        ParticleSpawnManager.Instance.SpawnParticle(ParticleSpawnManager.Particle.EnemyDie, transform.position);
    }

    private void OnDisable() {
        trailRenderer.Clear();
    }
}
