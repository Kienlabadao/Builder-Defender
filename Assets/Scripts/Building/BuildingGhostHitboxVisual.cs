using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class BuildingGhostHitboxVisual : MonoBehaviour {
    private BoxCollider2D boxCollider2D;
    private SpriteRenderer hitboxSpriteRenderer;

    private void Awake() {
        hitboxSpriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start() {
        BuildingManager.Instance.OnBuildModeActive += BuildManager_OnBuildModeActive;
        BuildingManager.Instance.OnBuildModeInactive += BuildingManager_OnBuildModeInactive;

        if (BuildingManager.Instance.IsBuildModeActive()) {
            Show(BuildingManager.Instance.GetActiveBuildingSO());
        } else {
            Hide();
        }
    }

    private void OnDestroy() {
        BuildingManager.Instance.OnBuildModeActive -= BuildManager_OnBuildModeActive;
        BuildingManager.Instance.OnBuildModeInactive -= BuildingManager_OnBuildModeInactive;
    }

    private void MatchSpriteToCollider() {
        Vector2 colliderSize = boxCollider2D.size;
        Bounds spriteBounds = hitboxSpriteRenderer.sprite.bounds;

        Vector2 scale = new Vector2(
            colliderSize.x / spriteBounds.size.x,
            colliderSize.y / spriteBounds.size.y
        );

        hitboxSpriteRenderer.transform.localScale = scale;

        hitboxSpriteRenderer.transform.localPosition =
            boxCollider2D.offset -
            Vector2.Scale(spriteBounds.center, scale);
    }

    private void BuildingManager_OnBuildModeInactive(object sender, System.EventArgs e) {
        Hide();
    }

    private void BuildManager_OnBuildModeActive(object sender, BuildingManager.OnBuildModeActiveEventArgs e) {
        Show(e.activeBuildingSO);
    }

    private void Show(BuildingSO buildingSO) {
        boxCollider2D = buildingSO.prefab.GetComponent<BoxCollider2D>();

        MatchSpriteToCollider();

        gameObject.SetActive(true);
    }

    private void Hide() {
        gameObject.SetActive(false);
    }
}
