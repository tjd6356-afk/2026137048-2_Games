using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

[DisallowMultipleComponent, RequireComponent(typeof(Camera))]
public sealed class PlayerCameraController : MonoBehaviour
{
    [Header("Zoom Settings")]
    [SerializeField, Range(1f, 179f)] private float minFOV = 15f;
    [SerializeField, Range(1f, 179f)] private float maxFOV = 80f;
    [SerializeField, Min(0.1f)] private float zoomSpeed = 5f;

    [Header("Move Settings")]
    [SerializeField, Min(0.01f)] private float dragSpeed = 1f;
    [SerializeField, Tooltip("캐릭터가 서 있는 월드 Z 좌표")]
    private float targetZ = 0f;

    [Header("Ground Limit")]
    [SerializeField, Tooltip("평평한 바닥의 Box Collider를 연결하세요.")]
    private BoxCollider groundCollider;
    [SerializeField, Min(0.01f), Tooltip("바닥 윗면과 카메라의 근거리 클리핑 평면 사이의 최소 간격")]
    private float groundPadding = 0.1f;

    [Header("UI Settings")]
    [SerializeField] private bool ignoreUI = true;

    private Camera cam;
    private bool dragging;
    private Vector2 previous;
    private float fixedZ;

    private void Awake()
    {
        cam = GetComponent<Camera>();
        cam.orthographic = false;
        cam.fieldOfView = Mathf.Clamp(cam.fieldOfView, minFOV, maxFOV);
        fixedZ = transform.position.z;
        if (!groundCollider || !groundCollider.enabled || !groundCollider.gameObject.activeInHierarchy)
            Debug.LogWarning("카메라 높이 제한을 위해 활성화된 바닥 Box Collider를 Ground Collider에 연결하세요.", this);
        ApplyGroundLimit();
    }

    private void OnValidate() => maxFOV = Mathf.Max(minFOV, maxFOV);
    private void OnDisable() => dragging = false;
    private void OnApplicationFocus(bool focused) => dragging = false;

    private void LateUpdate()
    {
        Mouse mouse = Mouse.current;
        if (mouse != null && Application.isFocused && cam.pixelHeight > 0)
            HandleInput(mouse);
        else
            dragging = false;

        // 휠로 시야각이 바뀌거나 입력이 없는 프레임에도 높이를 검사합니다.
        ApplyGroundLimit();
    }

    private void HandleInput(Mouse mouse)
    {
        Vector2 pos = mouse.position.ReadValue();
        bool allowed = cam.pixelRect.Contains(pos) &&
            !(ignoreUI && EventSystem.current != null &&
              EventSystem.current.IsPointerOverGameObject());

        float wheel = mouse.scroll.ReadValue().y;
        if (allowed && wheel != 0f)
            cam.fieldOfView = Mathf.Clamp(cam.fieldOfView - Mathf.Sign(wheel) * zoomSpeed,
                                          minFOV, maxFOV);

        if (mouse.leftButton.wasPressedThisFrame)
        {
            dragging = allowed;
            previous = pos;
        }
        if (!mouse.leftButton.isPressed) dragging = false;
        if (!dragging) return;

        Plane plane = new Plane(Vector3.forward, new Vector3(0f, 0f, targetZ));
        Ray from = cam.ScreenPointToRay(previous);
        Ray to = cam.ScreenPointToRay(pos);
        if (plane.Raycast(from, out float a) && plane.Raycast(to, out float b))
        {
            Vector3 move = (from.GetPoint(a) - to.GetPoint(b)) * dragSpeed;
            transform.position += new Vector3(move.x, move.y, 0f);
        }
        previous = pos;
    }

    private void ApplyGroundLimit()
    {
        Vector3 pos = transform.position;
        pos.z = fixedZ;
        if (groundCollider && groundCollider.enabled && groundCollider.gameObject.activeInHierarchy)
        {
            // 카메라 중심과 Near Clip Plane 네 모서리 중 가장 낮은 점을 보호합니다.
            float lowestY = pos.y;
            for (int i = 0; i < 4; i++)
            {
                Vector3 corner = new Vector3(i % 2, i / 2, cam.nearClipPlane);
                lowestY = Mathf.Min(lowestY, cam.ViewportToWorldPoint(corner).y);
            }
            float floorY = groundCollider.bounds.max.y + groundPadding;
            pos.y += Mathf.Max(0f, floorY - lowestY);
        }
        transform.position = pos;
    }
}
