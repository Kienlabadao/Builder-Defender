using UnityEngine;

public class EnemyVisual : MonoBehaviour {
    [SerializeField] private TrailRenderer trailRenderer;

    private void OnDisable() {
        trailRenderer.Clear();
    }
}
