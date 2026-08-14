using UnityEngine;
using UnityEngine.InputSystem;

// "working" 같은 작업 장소 오브젝트에 부착합니다.
// 선택된 직원이 있는 상태에서 이 오브젝트를 좌클릭하면 작업 배치 패널(WorkingSelectPanel)을 띄웁니다.
// 콜라이더가 반드시 필요합니다 (레이캐스트로 클릭을 감지하기 때문).
public class WorkingClickable : MonoBehaviour
{
    [Header("연결할 패널")]
    [Tooltip("이 working을 클릭했을 때 활성화할 패널 컴포넌트입니다. (WorkingSelectPanelUI)")]
    public WorkingSelectPanelUI targetPanel;

    [Header("참조 대상")]
    [Tooltip("선택된 직원의 이동 명령을 위해 필요한 SelectionManager입니다. 비워두면 씬에서 자동으로 찾습니다.")]
    public SelectionManager selectionManager;

    [Header("공용 이동 경로")]
    public WaypointPath workPath;
    public WaypointPath returnPath;

    [Header("WorkBox 생산")]
    public WorkBoxProducer workBoxProducer;

    public float workTime = 5f;

    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main;

        if (selectionManager == null)
        {
            selectionManager = FindObjectOfType<SelectionManager>();
        }
    }

    void Update()
    {
        if (Mouse.current == null) return;
        if (!Mouse.current.leftButton.wasReleasedThisFrame) return;

        // 드래그 중이었다면(박스 선택) 이 클릭은 working 클릭으로 처리하지 않습니다.
        if (SelectionManager.IsDragging) return;

        if (mainCamera == null)
        {
            mainCamera = Camera.main;
            if (mainCamera == null) return;
        }

        Vector2 screenPos = Mouse.current.position.ReadValue();
        Ray ray = mainCamera.ScreenPointToRay(screenPos);

        if (Physics.Raycast(ray, out RaycastHit hit, 1000f))
        {
            // 이 working 오브젝트(자식 포함) 콜라이더를 클릭했는지 확인
            WorkingClickable clicked = hit.collider.GetComponentInParent<WorkingClickable>();
            if (clicked == this)
            {
                TryOpenPanel();
            }
        }
    }

    public WaypointPath GetReturnPath(WorkType type)
    {
        return returnPath;
    }

    void TryOpenPanel()
    {
        if (selectionManager == null ||
            targetPanel == null)
            return;

        // ---------------------------------
        // 이미 이 Working 때문에
        // 패널이 열려 있다면 닫는다.
        // ---------------------------------
        if (targetPanel.IsOpenFor(this))
        {
            targetPanel.ClosePanel();
            return;
        }

        // ---------------------------------
        // 패널이 닫혀있다면 직원 선택 확인
        // ---------------------------------
        var selected = selectionManager.GetSelected();

        if (selected == null ||
            selected.Count == 0)
            return;

        // 패널 열기
        targetPanel.Open(this, selected);
    }
    public WaypointPath GetPath(WorkType type)
    {
        return workPath;
    }
}
