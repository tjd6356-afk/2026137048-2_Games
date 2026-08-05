using System.Collections.Generic;
using UnityEngine;

public class WorkBoxProducer : MonoBehaviour
{
    [Header("WorkBox")]
    [Tooltip("생성할 WorkBox 프리팹")]
    public GameObject workBoxPrefab;

    [Tooltip("WorkBox가 생성될 위치")]
    public Transform spawnPoint;

    [Header("생산 설정")]
    [Tooltip("최대 WorkBox 생산량")]
    public int maxWorkBox = 10;

    [Tooltip("WorkBox 하나가 생산되는 시간")]
    public float productionInterval = 1f;

    [Header("생성 간격")]
    [Tooltip("WorkBox가 앞쪽으로 생성될 때의 간격")]
    public float boxSpacing = 0.6f;

    private List<GameObject> workBoxes = new List<GameObject>();

    private float productionTimer;

    public int CurrentWorkBoxCount
    {
        get { return workBoxes.Count; }
    }

    public int MaxWorkBox
    {
        get { return maxWorkBox; }
    }

    public bool IsFull
    {
        get { return workBoxes.Count >= maxWorkBox; }
    }

    void Update()
    {
        // WorkBox가 이미 최대치라면 생산하지 않음
        if (IsFull)
            return;

        // 생산 중인 직원이 없다면 생산하지 않음
        if (!HasWorkingEmployee())
            return;

        productionTimer += Time.deltaTime;

        if (productionTimer >= productionInterval)
        {
            productionTimer = 0f;

            CreateWorkBox();
        }
    }

    private bool HasWorkingEmployee()
    {
        EmployeeMover[] employees =
            FindObjectsByType<EmployeeMover>(
                FindObjectsSortMode.None);

        foreach (EmployeeMover employee in employees)
        {
            if (employee.State == EmployeeMover.EmployeeState.Working &&
                employee.CurrentWorking == GetComponent<WorkingClickable>())
            {
                return true;
            }
        }

        return false;
    }

    private void CreateWorkBox()
    {
        if (workBoxPrefab == null)
        {
            Debug.LogWarning(
                gameObject.name +
                " : WorkBox Prefab이 연결되지 않았습니다.");

            return;
        }

        if (spawnPoint == null)
        {
            Debug.LogWarning(
                gameObject.name +
                " : Spawn Point가 연결되지 않았습니다.");

            return;
        }

        if (IsFull)
            return;

        int index = workBoxes.Count;

        Vector3 spawnPosition =
            spawnPoint.position +
            spawnPoint.forward * (boxSpacing * index);

        GameObject newBox =
            Instantiate(
                workBoxPrefab,
                spawnPosition,
                spawnPoint.rotation);

        newBox.name = "WorkBox_" + (index + 1);

        workBoxes.Add(newBox);

        Debug.Log(
            gameObject.name +
            " WorkBox 생산 : " +
            CurrentWorkBoxCount +
            " / " +
            MaxWorkBox);
    }
}