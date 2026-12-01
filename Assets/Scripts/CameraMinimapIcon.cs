using System;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class CameraMinimapIcon : MonoBehaviour {
    [SerializeField] private CameraHandler cameraHandler;

    private SpriteRenderer spriteRenderer;
    private Sprite minimapIconSprite;

    private void Awake() {
        spriteRenderer = GetComponent<SpriteRenderer>();
        minimapIconSprite = spriteRenderer.sprite;

        cameraHandler.OnInitializeCompleted += CameraHandler_OnInitializeCompleted;
        cameraHandler.OnOrthographicSizeChanged += CameraHandler_OnOrthographicSizeChanged;
    }

    private void OnDestroy() {
        cameraHandler.OnInitializeCompleted -= CameraHandler_OnInitializeCompleted;
        cameraHandler.OnOrthographicSizeChanged -= CameraHandler_OnOrthographicSizeChanged;
    }

    private void CameraHandler_OnOrthographicSizeChanged(object sender, CameraHandler.OnZoomEventArgs e) {
        SetTransformScale();
    }

    private void CameraHandler_OnInitializeCompleted(object sender, EventArgs e) {
        SetTransformScale();
    }

    private void SetTransformScale() {
        float spriteOriginalWidth = minimapIconSprite.bounds.size.x;
        float spriteOriginalHeight = minimapIconSprite.bounds.size.y;

        float cameraViewHeight = cameraHandler.GetCameraHeight();
        float cameraViewWidth = cameraHandler.GetCameraWidth();
        float scaleX = cameraViewWidth / spriteOriginalWidth;
        float scaleY = cameraViewHeight / spriteOriginalHeight;

        transform.localScale = new Vector3(
            scaleX,
            scaleY,
            transform.localScale.z
        );
    }
}
