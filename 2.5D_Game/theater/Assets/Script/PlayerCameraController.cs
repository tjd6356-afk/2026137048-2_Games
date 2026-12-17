using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

[DisallowMultipleComponent]
[RequireComponent(typeof(Camera))]
public sealed class PlayerCameraController : MonoBehaviour
{
    [Header("Zoom Settings")]
    [SerializeField, Range(1f, 179f)]
    private float minFOV = 15f;

    [SerializeField, Range(1f, 179f)]
    private float maxFOV = 80f;

    [SerializeField, Min(0.1f)]
    private float zoomSpeed = 5f;

    [Header("Move Settings")]
    [SerializeField, Min(0.01f)]
    private float dragSpeed = 1f;

    [Tooltip("캐릭터가 위치한 월드 Z축 좌표")]
    [SerializeField]
    private float targetZ = 0f;

    [Header("UI Settings")]
    [SerializeField]
    private bool ignoreUI = true;

    private Camera cam;

    private bool dragging;
    private Vector2 previous;

    private float fixedZ;

    private void Awake()
    {
        cam = GetComponent<Camera>();

        // Perspective 모드 설정
        cam.orthographic = false;

        cam.fieldOfView = Mathf.Clamp(
            cam.fieldOfView,
            minFOV,
            maxFOV
        );

        // 최초 카메라 Z축 위치 저장
        fixedZ = transform.position.z;
    }

    private void OnValidate()
    {
        maxFOV = Mathf.Max(minFOV, maxFOV);
    }

    private void OnDisable()
    {
        dragging = false;
    }

    private void OnApplicationFocus(bool focused)
    {
        dragging = false;
    }

    private void LateUpdate()
    {
        Mouse mouse = Mouse.current;

        if (mouse == null ||
            !Application.isFocused ||
            cam.pixelHeight <= 0)
        {
            dragging = false;
            return;
        }

        Vector2 mousePosition = mouse.position.ReadValue();

        bool allowed = cam.pixelRect.Contains(mousePosition) &&
            !(ignoreUI &&
              EventSystem.current != null &&
              EventSystem.current.IsPointerOverGameObject());

        HandleZoom(mouse, allowed);
        HandleDrag(mouse, mousePosition, allowed);

        // Z축 위치 고정
        Vector3 position = transform.position;
        position.z = fixedZ;
        transform.position = position;
    }

    private void HandleZoom(Mouse mouse, bool allowed)
    {
        if (!allowed)
            return;

        float scroll = mouse.scroll.ReadValue().y;

        if (scroll == 0f)
            return;

        float targetFOV = cam.fieldOfView;

        // 휠 위로 올리면 확대
        if (scroll > 0f)
        {
            targetFOV -= zoomSpeed;
        }
        // 휠 아래로 내리면 축소
        else
        {
            targetFOV += zoomSpeed;
        }

        cam.fieldOfView = Mathf.Clamp(
            targetFOV,
            minFOV,
            maxFOV
        );
    }

    private void HandleDrag(
        Mouse mouse,
        Vector2 mousePosition,
        bool allowed)
    {
        if (mouse.leftButton.wasPressedThisFrame)
        {
            dragging = allowed;
            previous = mousePosition;
        }

        if (!mouse.leftButton.isPressed)
        {
            dragging = false;
        }

        if (!dragging)
            return;

        // 캐릭터가 위치한 XY 평면 생성
        Plane dragPlane = new Plane(
            Vector3.forward,
            new Vector3(0f, 0f, targetZ)
        );

        Ray previousRay = cam.ScreenPointToRay(previous);
        Ray currentRay = cam.ScreenPointToRay(mousePosition);

        if (dragPlane.Raycast(previousRay, out float previousDistance) &&
            dragPlane.Raycast(currentRay, out float currentDistance))
        {
            Vector3 previousWorld =
                previousRay.GetPoint(previousDistance);

            Vector3 currentWorld =
                currentRay.GetPoint(currentDistance);

            Vector3 movement =
                (previousWorld - currentWorld) * dragSpeed;

            movement.z = 0f;

            transform.position += movement;
        }

        previous = mousePosition;
    }
}