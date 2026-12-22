using UnityEngine;

[DisallowMultipleComponent]
public class BattleGridManager : MonoBehaviour
{
    [Header("Map Settings")]
    [SerializeField] private BoxCollider mapCollider;

    [Header("Grid Settings")]
    [SerializeField, Min(1)] private int gridWidth = 16;
    [SerializeField, Min(1)] private int gridHeight = 16;

    [Header("Grid Height")]
    [SerializeField] private float groundOffset = 0f;

    [Header("Gizmos Settings")]
    [SerializeField] private bool showGrid = true;
    [SerializeField] private bool showCellCenter = true;
    [SerializeField] private Color gridColor = Color.white;
    [SerializeField] private Color centerColor = Color.yellow;
    [SerializeField] private float gizmoOffset = 0.03f;

    public int GridWidth => gridWidth;
    public int GridHeight => gridHeight;

    public bool IsReady => mapCollider != null;

    public float CellWidth =>
        IsReady ? mapCollider.bounds.size.x / gridWidth : 0f;

    public float CellHeight =>
        IsReady ? mapCollider.bounds.size.z / gridHeight : 0f;

    // 그리드 범위 확인
    public bool IsValidCell(int x, int z)
    {
        return x >= 0 && x < gridWidth &&
               z >= 0 && z < gridHeight;
    }

    // 그리드 좌표를 월드 좌표로 변환
    public Vector3 GetCellCenter(int x, int z)
    {
        if (!IsReady)
            return transform.position;

        x = Mathf.Clamp(x, 0, gridWidth - 1);
        z = Mathf.Clamp(z, 0, gridHeight - 1);

        Bounds bounds = mapCollider.bounds;

        float worldX =
            bounds.min.x + (x + 0.5f) * CellWidth;

        float worldZ =
            bounds.min.z + (z + 0.5f) * CellHeight;

        float worldY =
            bounds.max.y + groundOffset;

        return new Vector3(worldX, worldY, worldZ);
    }

    // 월드 좌표를 그리드 좌표로 변환
    public Vector2Int WorldToGrid(Vector3 worldPosition)
    {
        if (!IsReady)
            return new Vector2Int(-1, -1);

        Bounds bounds = mapCollider.bounds;

        int x = Mathf.FloorToInt(
            (worldPosition.x - bounds.min.x) / CellWidth
        );

        int z = Mathf.FloorToInt(
            (worldPosition.z - bounds.min.z) / CellHeight
        );

        return new Vector2Int(x, z);
    }

    // Scene 화면에 그리드 표시
    private void OnDrawGizmos()
    {
        if (!showGrid || !IsReady)
            return;

        Bounds bounds = mapCollider.bounds;

        float y = bounds.max.y +
                  groundOffset +
                  gizmoOffset;

        Gizmos.color = gridColor;

        // X축 그리드 선
        for (int x = 0; x <= gridWidth; x++)
        {
            float worldX =
                bounds.min.x + x * CellWidth;

            Vector3 start = new Vector3(
                worldX, y, bounds.min.z
            );

            Vector3 end = new Vector3(
                worldX, y, bounds.max.z
            );

            Gizmos.DrawLine(start, end);
        }

        // Z축 그리드 선
        for (int z = 0; z <= gridHeight; z++)
        {
            float worldZ =
                bounds.min.z + z * CellHeight;

            Vector3 start = new Vector3(
                bounds.min.x, y, worldZ
            );

            Vector3 end = new Vector3(
                bounds.max.x, y, worldZ
            );

            Gizmos.DrawLine(start, end);
        }

        // 각 칸의 중앙 표시
        if (showCellCenter)
        {
            Gizmos.color = centerColor;

            float radius =
                Mathf.Min(CellWidth, CellHeight) * 0.05f;

            for (int x = 0; x < gridWidth; x++)
            {
                for (int z = 0; z < gridHeight; z++)
                {
                    Vector3 center = GetCellCenter(x, z);

                    center.y += gizmoOffset;

                    Gizmos.DrawSphere(center, radius);
                }
            }
        }
    }
}