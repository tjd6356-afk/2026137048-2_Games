using UnityEngine;

[DisallowMultipleComponent]
public class CharacterGridPlacement : MonoBehaviour
{
    [Header("Grid Reference")]
    [SerializeField] private BattleGridManager gridManager;

    [Header("Grid Position")]
    [SerializeField, Min(0)] private int gridX = 0;
    [SerializeField, Min(0)] private int gridZ = 0;

    [Header("Placement Settings")]
    [SerializeField] private bool placeOnStart = true;
    [SerializeField] private float heightOffset = 0f;

    public int GridX => gridX;
    public int GridZ => gridZ;

    private void Start()
    {
        if (placeOnStart)
        {
            PlaceOnGrid();
        }
    }

    // 현재 설정된 그리드 좌표에 배치
    [ContextMenu("Place On Grid")]
    public void PlaceOnGrid()
    {
        if (gridManager == null || !gridManager.IsReady)
        {
            Debug.LogWarning(
                "Grid Manager가 설정되지 않았습니다.",
                this
            );

            return;
        }

        gridX = Mathf.Clamp(
            gridX, 0, gridManager.GridWidth - 1
        );

        gridZ = Mathf.Clamp(
            gridZ, 0, gridManager.GridHeight - 1
        );

        Vector3 targetPosition =
            gridManager.GetCellCenter(gridX, gridZ);

        targetPosition.y += heightOffset;

        transform.position = targetPosition;
    }

    // 새로운 그리드 좌표로 이동
    public void SetGridPosition(int x, int z)
    {
        if (gridManager == null || !gridManager.IsReady)
            return;

        if (!gridManager.IsValidCell(x, z))
        {
            Debug.LogWarning("그리드 범위를 벗어났습니다.");
            return;
        }

        gridX = x;
        gridZ = z;

        PlaceOnGrid();
    }

    // 현재 캐릭터를 가장 가까운 칸 중앙에 배치
    [ContextMenu("Snap To Nearest Cell")]
    public void SnapToNearestCell()
    {
        if (gridManager == null || !gridManager.IsReady)
            return;

        Vector2Int cell =
            gridManager.WorldToGrid(transform.position);

        gridX = Mathf.Clamp(
            cell.x, 0, gridManager.GridWidth - 1
        );

        gridZ = Mathf.Clamp(
            cell.y, 0, gridManager.GridHeight - 1
        );

        PlaceOnGrid();
    }

    // 배치 예정 위치 표시
    private void OnDrawGizmosSelected()
    {
        if (gridManager == null || !gridManager.IsReady)
            return;

        if (!gridManager.IsValidCell(gridX, gridZ))
            return;

        Vector3 center =
            gridManager.GetCellCenter(gridX, gridZ);

        center.y += heightOffset + 0.05f;

        Gizmos.color = Color.green;

        Gizmos.DrawWireCube(
            center,
            new Vector3(
                gridManager.CellWidth,
                0.1f,
                gridManager.CellHeight
            )
        );

        Gizmos.DrawLine(
            center,
            center + Vector3.up * 3f
        );
    }
}