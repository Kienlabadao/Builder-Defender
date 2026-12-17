using System;
using Unity.Cinemachine;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.InputSystem;

[AutoStaticsCleanup]
[RequireComponent(typeof(CinemachineCamera))]
public partial class CameraHandler : MonoBehaviour {
    public static CameraHandler Instance { get; private set; }

    private const string PLAYER_PREFS_EDGE_SCROLLING = "EdgeScrolling";
    private const string PLAYER_PREFS_SCREEN_SHAKE_INTENSITY = "ScreenShakeIntensity";
    private const int MAX_SCREEN_SHAKE_INTENSITY = 10;
    private const float MOVEMENT_MAGNITUDE = 1f;

    private enum ZoomDirection {
        Normal,
        Inverted
    }

    public event EventHandler OnInitializeCompleted;
    public event EventHandler<OnZoomEventArgs> OnOrthographicSizeChanged;
    public class OnZoomEventArgs : EventArgs {
        public float orthographicSize;
    }
    public event EventHandler OnScreenShakeIntensityChanged;

    [SerializeField] private Collider2D cameraBound;
    [SerializeField] private float moveSpeed = 30f;
    [SerializeField] private float minOrthographicSize = 15f;
    [SerializeField] private float maxOrthographicSize = 40f;
    [SerializeField] private float defaultOrthographicSize = 15f;
    [SerializeField] private float zoomAmount = 2f;
    [SerializeField] private float zoomSpeed = 5f;
    [SerializeField] private ZoomDirection zoomDirection = ZoomDirection.Normal;
    [SerializeField] private float edgeScrollingSize = 30f;
    [SerializeField] private bool defaultUseEdgeScroll = true;
    [SerializeField] private int defaultScreenShakeIntensity = MAX_SCREEN_SHAKE_INTENSITY;
    [SerializeField] private float shakeExponent = 2f;
    [SerializeField] private float warpPositionSpeed = 100f;
    [SerializeField] private float warpOrthogaphicSizeSpeed = 50f;

    private CinemachineCamera cinemachineCamera;
    private CinemachineBasicMultiChannelPerlin cinemachineBasicMultiChannelPerlin;
    private Camera outputCamera;
    private float orthographicSize;
    private float targetOrthographicSize;
    private bool edgeScrolling;
    private bool isCameraShaking;
    private float startingIntensity;
    private float shakeTimerMax;
    private float shakeTimer;
    private int screenShakeIntensity;
    private bool useScreenShake;
    private bool isWarpCamera = false;
    private Vector3 warpPosition;
    private bool isWarpOrthographicSize = false;

    private void Awake() {
        if (Instance != null && Instance != this) {
            Debug.LogError("There is more than one CameraHandler instance!");
        }
        Instance = this;

        cinemachineCamera = GetComponent<CinemachineCamera>();
        cinemachineBasicMultiChannelPerlin = cinemachineCamera.GetComponent<CinemachineBasicMultiChannelPerlin>();

        edgeScrolling = PlayerPrefsUtils.GetBool(PLAYER_PREFS_EDGE_SCROLLING, defaultUseEdgeScroll);
        screenShakeIntensity = PlayerPrefs.GetInt(PLAYER_PREFS_SCREEN_SHAKE_INTENSITY, defaultScreenShakeIntensity);

        useScreenShake = screenShakeIntensity > 0;
    }

    private void Start() {
        GameManager.Instance.OnStateChanged += GameManager_OnStateChanged;

        outputCamera = GetUnityCamera(cinemachineCamera);

        cinemachineCamera.Lens.OrthographicSize = defaultOrthographicSize;
        orthographicSize = defaultOrthographicSize;
        targetOrthographicSize = defaultOrthographicSize;

        OnInitializeCompleted?.Invoke(this, EventArgs.Empty);
    }



    private void Update() {
        if (isWarpCamera) {
            HandleWarpCamera();
        } else {
            HandleMovement();
        }

        if (isWarpOrthographicSize) {
            HandleWarpOrthographicSize();
        } else {
            HandleZoom();
        }

        HandleCameraShake();
    }

    private void OnDestroy() {
        GameManager.Instance.OnStateChanged -= GameManager_OnStateChanged;
    }

    private void GameManager_OnStateChanged(object sender, EventArgs e) {
        if (GameManager.Instance.IsPreparingGameOver()) {
            WarpCamera(BuildingManager.Instance.GetHQBuilding().transform.position);
            WarpOrthographicSizeToDefault();
        }
    }

    private void HandleMovement() {
        Vector2 inputVector = GameInputManager.Instance.GetMovementVectorNormalized();
        if (edgeScrolling) {
            inputVector += GetMovementEdgeScrolling();
        }

        Vector3 moveDir = Vector3.ClampMagnitude(new Vector2(inputVector.x, inputVector.y), MOVEMENT_MAGNITUDE);
        Vector3 movePos = transform.position + (moveSpeed * Time.deltaTime * moveDir);

        if (cameraBound != null) {
            Bounds bounds = cameraBound.bounds;
            float cameraHalfHeight = GetCameraHeight() / 2;
            float cameraHalfWidth = GetCameraWidth() / 2;

            movePos.x = Mathf.Clamp(movePos.x, bounds.min.x + cameraHalfWidth, bounds.max.x - cameraHalfWidth);
            movePos.y = Mathf.Clamp(movePos.y, bounds.min.y + cameraHalfHeight, bounds.max.y - cameraHalfHeight);
        }

        transform.position = movePos;
    }

    private Vector2 GetMovementEdgeScrolling() {
        Vector2 inputVector = Vector2.zero;
        Vector2 mousePos = Pointer.current.position.ReadValue();

        if (mousePos.x > Screen.width - edgeScrollingSize) {
            inputVector.x = 1f;
        }
        if (mousePos.x < edgeScrollingSize) {
            inputVector.x = -1f;
        }
        if (mousePos.y > Screen.height - edgeScrollingSize) {
            inputVector.y = 1f;
        }
        if (mousePos.y < edgeScrollingSize) {
            inputVector.y = -1f;
        }

        return inputVector;
    }

    private void HandleWarpCamera() {
        transform.position = Vector3.MoveTowards(
            transform.position,
            warpPosition,
            warpPositionSpeed * Time.unscaledDeltaTime
        );

        if (transform.position == warpPosition) {
            isWarpCamera = false;
        }
    }

    private void HandleZoom() {
        float zoomDelta = zoomDirection switch {
            ZoomDirection.Normal => -GameInputManager.Instance.GetZoomDelta(),
            ZoomDirection.Inverted => GameInputManager.Instance.GetZoomDelta(),
            _ => throw new NotImplementedException($"ZoomDirection {zoomDirection} not implemented!"),
        };

        targetOrthographicSize += zoomDelta * zoomAmount;

        Zoom(false);
    }

    private void HandleWarpOrthographicSize() {
        Zoom(true);

        if (orthographicSize == targetOrthographicSize) {
            isWarpOrthographicSize = false;
        }
    }

    private void Zoom(bool isWarpZoom) {
        targetOrthographicSize = Mathf.Clamp(
            targetOrthographicSize,
            minOrthographicSize,
            maxOrthographicSize
        );

        if (isWarpZoom) {
            orthographicSize = Mathf.MoveTowards(
                orthographicSize,
                targetOrthographicSize,
                warpOrthogaphicSizeSpeed * Time.unscaledDeltaTime
            );
        } else {
            orthographicSize = Mathf.Lerp(
                orthographicSize,
                targetOrthographicSize,
                zoomSpeed * Time.deltaTime
            );
        }

        cinemachineCamera.Lens.OrthographicSize = orthographicSize;

        if (orthographicSize != targetOrthographicSize) {
            OnOrthographicSizeChanged?.Invoke(this, new OnZoomEventArgs {
                orthographicSize = orthographicSize
            });
        }
    }

    private void HandleCameraShake() {
        if (useScreenShake && isCameraShaking) {
            shakeTimer -= Time.unscaledDeltaTime;
            float shakeAmplitude = Mathf.Lerp(
                startingIntensity,
                0f,
                Mathf.Pow(1 - (shakeTimer / shakeTimerMax), shakeExponent)
            );

            cinemachineBasicMultiChannelPerlin.AmplitudeGain = shakeAmplitude;

            if (shakeTimer <= 0) {
                isCameraShaking = false;
            }
        }
    }

    private Camera GetUnityCamera(CinemachineCamera cinemachineCamera) {
        CinemachineBrain cinemachineBrain = CinemachineCore.FindPotentialTargetBrain(cinemachineCamera);

        if (cinemachineBrain != null) {
            return cinemachineBrain.OutputCamera;
        } else {
            Debug.LogError($"No matching CinemachineBrain found for '{cinemachineCamera.Name}'. Ensure an active CinemachineBrain exists in the scene with a matching Channel/Layer mask.", cinemachineCamera);

            return null;
        }
    }

    public void SetEdgeScrolling(bool edgeScrolling) {
        this.edgeScrolling = edgeScrolling;

        PlayerPrefsUtils.SetBool(PLAYER_PREFS_EDGE_SCROLLING, edgeScrolling);
    }

    public void ShakeCamera(float intensity, float duration) {
        if (useScreenShake) {
            startingIntensity = intensity * GetScreenShakeIntensityNormalized();
            cinemachineBasicMultiChannelPerlin.AmplitudeGain = startingIntensity;

            shakeTimerMax = duration;
            shakeTimer = shakeTimerMax;

            isCameraShaking = true;
        }
    }

    public void WarpCamera(Vector2 warpPosition) {
        this.warpPosition = new Vector3(warpPosition.x, warpPosition.y, transform.position.z);
        isWarpCamera = true;
    }

    public void WarpOrthographicSize(float orthographicSize) {
        targetOrthographicSize = orthographicSize;
        isWarpOrthographicSize = true;
    }

    public void WarpOrthographicSizeToDefault() {
        WarpOrthographicSize(defaultOrthographicSize);
    }

    public bool GetEdgeScrolling() {
        return edgeScrolling;
    }

    public float GetCameraAspectRatio() {
        return outputCamera.aspect;
    }

    public float GetCameraOrthographicSize() {
        return cinemachineCamera.Lens.OrthographicSize;
    }

    public float GetCameraHeight() {
        return GetCameraOrthographicSize() * 2;
    }

    public float GetCameraWidth() {
        return GetCameraHeight() * GetCameraAspectRatio();
    }
    public void ChangeScreenShakeIntensity(int newScreenShakeIntensity) {
        screenShakeIntensity = Mathf.Clamp(newScreenShakeIntensity, 0, MAX_SCREEN_SHAKE_INTENSITY);

        PlayerPrefs.SetInt(PLAYER_PREFS_SCREEN_SHAKE_INTENSITY, screenShakeIntensity);
        PlayerPrefs.Save();

        useScreenShake = screenShakeIntensity > 0;

        OnScreenShakeIntensityChanged?.Invoke(this, EventArgs.Empty);
    }

    public int GetScreenShakeIntensity() {
        return screenShakeIntensity;
    }

    public float GetScreenShakeIntensityNormalized() {
        return ((float)screenShakeIntensity) / MAX_SCREEN_SHAKE_INTENSITY;
    }
}
