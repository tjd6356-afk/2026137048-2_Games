using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

[DisallowMultipleComponent, RequireComponent(typeof(Camera))]
public sealed class PlayerCameraController : MonoBehaviour
{
    [Header("Zoom Settings")]
    [SerializeField, Range(1f, 179f)] private float fixedFOV = 60f;
    [SerializeField, Min(0.01f)] private float zoomMoveStep = 1.5f;

    [Header("Move Settings")]
    [SerializeField, Min(0.01f)] private float dragSpeed = 1f;
    [SerializeField, Min(0.1f)] private float panReferenceDistance = 15f;

    [Header("Rotation Settings")]
    [SerializeField, Min(0.01f)] private float rotationSensitivity = 0.2f;
    [SerializeField, Range(0f, 89f)] private float maxLookUp = 75f;
    [SerializeField, Range(0f, 89f)] private float maxLookDown = 80f;

    [Header("Ground Limit")]
    [SerializeField] private BoxCollider groundCollider;
    [SerializeField, Min(0.01f)] private float groundPadding = 0.1f;

    [Header("UI Settings")]
    [SerializeField] private bool ignoreUI = true;

    private Camera cam;
    private bool panning;
    private bool rotating;
    private Vector2 previousMousePosition;
    private float yaw;
    private float pitch;

    private bool HasGround =>
        groundCollider != null &&
        groundCollider.enabled &&
        groundCollider.gameObject.activeInHierarchy;

    private void Awake()
    {
        cam = GetComponent<Camera>();
        cam.orthographic = false;
        cam.fieldOfView = fixedFOV;

        yaw = transform.eulerAngles.y;
        pitch = Mathf.Clamp(
            Mathf.DeltaAngle(0f, transform.eulerAngles.x),
            -maxLookUp, maxLookDown
        );

        ApplyRotation();

        if (!HasGround)
            Debug.LogWarning("Ground Collider에 맵 바닥의 Box Collider를 연결하세요.", this);

        ApplyGroundLimit();
    }

    private void OnDisable() => ResetDrag();
    private void OnApplicationFocus(bool focused) => ResetDrag();

    private void ResetDrag()
    {
        panning = false;
        rotating = false;
    }

    private void LateUpdate()
    {
        Mouse mouse = Mouse.current;

        if (mouse != null && Application.isFocused && cam.pixelHeight > 0)
            HandleInput(mouse);
        else
            ResetDrag();

        ApplyGroundLimit();
    }

    private void HandleInput(Mouse mouse)
    {
        Vector2 position = mouse.position.ReadValue();

        bool allowed = cam.pixelRect.Contains(position) &&
            !(ignoreUI && EventSystem.current != null &&
              EventSystem.current.IsPointerOverGameObject());

        // 우클릭 회전이 좌클릭 이동보다 우선합니다.
        if (mouse.rightButton.wasPressedThisFrame)
        {
            rotating = allowed;
            if (rotating)
            {
                panning = false;
                previousMousePosition = position;
            }
        }

        if (!mouse.rightButton.isPressed)
            rotating = false;

        if (mouse.leftButton.wasPressedThisFrame)
        {
            panning = allowed && !mouse.rightButton.isPressed;
            if (panning)
                previousMousePosition = position;
        }

        if (!mouse.leftButton.isPressed)
            panning = false;

        if (rotating)
        {
            Rotate(position - previousMousePosition);
        }
        else if (panning)
        {
            Pan(position - previousMousePosition);
        }

        previousMousePosition = position;

        // 회전/이동 직후 바닥을 보호한 다음 줌을 처리합니다.
        ApplyGroundLimit();

        float wheel = mouse.scroll.ReadValue().y;
        if (allowed && !Mathf.Approximately(wheel, 0f))
            Dolly(Mathf.Sign(wheel) * zoomMoveStep);
    }

    private void Rotate(Vector2 delta)
    {
        // 오른쪽 드래그: 오른쪽 회전
        yaw = Mathf.Repeat(yaw + delta.x * rotationSensitivity, 360f);

        // 위쪽 드래그: 위를 바라봄 / 아래쪽 드래그: 아래를 바라봄
        pitch = Mathf.Clamp(
            pitch - delta.y * rotationSensitivity,
            -maxLookUp, maxLookDown
        );

        ApplyRotation();
    }

    private void ApplyRotation()
    {
        transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
    }

    private void Pan(Vector2 delta)
    {
        // 현재 카메라 화면의 가로/세로 방향으로 드래그합니다.
        float worldPerPixel =
            2f * panReferenceDistance *
            Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad) /
            cam.pixelHeight;

        Vector3 movement =
            -transform.right * delta.x -
            transform.up * delta.y;

        transform.position += movement * (worldPerPixel * dragSpeed);
    }

    private void Dolly(float distance)
    {
        // FOV가 아닌 실제 카메라 위치를 변경합니다.
        Vector3 movement = transform.forward * distance;

        if (HasGround && movement.y < 0f)
        {
            // 바닥에 닿으면 이동 방향 전체를 제한합니다.
            // Y만 강제로 올려 카메라가 옆으로 밀리는 현상을 방지합니다.
            float floorY = groundCollider.bounds.max.y + groundPadding;
            float clearance = Mathf.Max(0f, GetLowestCameraY() - floorY);
            float fraction = Mathf.Clamp01(clearance / -movement.y);
            movement *= fraction;
        }

        transform.position += movement;
    }

    private float GetLowestCameraY()
    {
        // 카메라 위치와 Near Clip Plane의 네 모서리를 보호합니다.
        float lowestY = transform.position.y;

        for (int i = 0; i < 4; i++)
        {
            Vector3 corner = new Vector3(i % 2, i / 2, cam.nearClipPlane);
            lowestY = Mathf.Min(lowestY, cam.ViewportToWorldPoint(corner).y);
        }

        return lowestY;
    }

    private void ApplyGroundLimit()
    {
        if (!HasGround)
            return;

        float floorY = groundCollider.bounds.max.y + groundPadding;
        float correction = Mathf.Max(0f, floorY - GetLowestCameraY());

        if (correction > 0f)
            transform.position += Vector3.up * correction;
    }
}
