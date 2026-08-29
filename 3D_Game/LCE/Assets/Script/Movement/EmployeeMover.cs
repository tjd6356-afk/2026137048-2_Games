using UnityEngine;
using System;

public class EmployeeMover : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 3f;

    [Header("Rotation")]
    [Tooltip("회전 속도(클수록 빨리 회전)")]
    public float rotationSpeed = 10f;

    [Header("Debug")]
    public bool drawTarget = true;

    private WaypointPath currentPath;
    private int currentPointIndex;

    public Action OnPathFinished;

    public bool IsMoving { get; private set; }

    public EmployeeState State { get; private set; } = EmployeeState.Idle;

    private WaypointPath workPath;
    private WaypointPath returnPath;

    private float workTimer;

    private WorkingClickable currentWorking;

    public WorkingClickable CurrentWorking
    {
        get { return currentWorking; }
    }

    private EmployeeStats stats;

    private WorkType currentWorkType = WorkType.None;

    private void Awake()
    {
        stats = GetComponent<EmployeeStats>();
    }

    void Update()
    {
        switch (State)
        {
            case EmployeeState.Idle:
                break;

            case EmployeeState.WalkingToWork:

                Move();
                Rotate();

                break;

            case EmployeeState.Working:

                workTimer -= Time.deltaTime;

                if (workTimer <= 0f)
                {
                    ProduceOneBox();
                }

                break;

            case EmployeeState.WalkingHome:

                Move();
                Rotate();

                break;
        }
    }

    public enum EmployeeState
    {
        Idle,

        WalkingToWork,

        Working,

        WalkingHome
    }

    public void MoveAlongPath(WaypointPath path)
    {
        if (path == null)
            return;

        if (path.PointCount == 0)
            return;

        currentPath = path;
        currentPointIndex = 0;

        IsMoving = true;

        OnPathFinished = null;
    }

    public void StartWork(
    WorkingClickable working,
    WorkType type)
    {
        if (working == null)
            return;


        currentWorking = working;
        currentWorkType = type;


        workPath = working.workPath;
        returnPath = working.returnPath;


        // 처음에는 작업장으로 이동
        State = EmployeeState.WalkingToWork;


        MoveAlongPath(workPath);
    }

    private void Move()
    {
        Transform target = currentPath.GetPoint(currentPointIndex);

        if (target == null)
        {
            Stop();
            return;
        }

        Vector3 direction = (target.position - transform.position).normalized;

        // 이동
        float finalMoveSpeed = moveSpeed;

        if (stats != null)
        {
            finalMoveSpeed *= stats.MoveSpeedMultiplier;
        }

        transform.position +=
            direction *
            finalMoveSpeed *
            Time.deltaTime;

        float distance =
            Vector3.Distance(
                transform.position,
                target.position);

        if (distance < 0.05f)
        {
            currentPointIndex++;

            if (currentPointIndex >= currentPath.PointCount)
            {
                if (currentPath.loop)
                {
                    currentPointIndex = 0;
                }
                else
                {
                    Stop();
                }
            }
        }
    }

    private void Rotate()
    {
        Transform target = currentPath.GetPoint(currentPointIndex);

        if (target == null)
            return;

        Vector3 direction = target.position - transform.position;

        // 위아래 회전 방지
        direction.y = 0f;

        // 너무 가까우면 회전하지 않음
        if (direction.sqrMagnitude < 0.0001f)
            return;

        Quaternion targetRotation = Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime);
    }

    public void Stop()
    {
        IsMoving = false;

        switch (State)
        {
            case EmployeeState.WalkingToWork:

                State =
                    EmployeeState.Working;

                // 첫 WorkBox 생산 타이머 시작
                workTimer =
                    GetWorkTime();

                break;

            case EmployeeState.WalkingHome:

                State = EmployeeState.Idle;

                currentWorking = null;
                currentPath = null;

                workPath = null;
                returnPath = null;

                currentWorkType = WorkType.None;

                break;
        }

        OnPathFinished?.Invoke();
    }

    private void OnDrawGizmosSelected()
    {
        if (!drawTarget)
            return;

        if (currentPath == null)
            return;

        if (!IsMoving)
            return;

        Transform target = currentPath.GetPoint(currentPointIndex);

        if (target == null)
            return;

        Gizmos.color = Color.red;

        Gizmos.DrawLine(
            transform.position,
            target.position);
    }

    private float GetWorkTime()
    {
        if (currentWorking == null)
            return 1f;


        float baseTime =
            currentWorking.workTime;


        // EmployeeStats가 없다면
        // 기본 작업 시간 그대로 사용
        if (stats == null)
            return baseTime;


        return
            baseTime *
            stats.WorkTimeMultiplier;
    }

    private bool RollWorkSuccess()
    {
        // Stats가 없으면 임시로 무조건 성공
        if (stats == null)
            return true;


        float randomValue =
            UnityEngine.Random.value;


        return
            randomValue <=
            stats.WorkSuccessChance;
    }

    private void ProduceOneBox()
    {
        if (currentWorking == null)
            return;


        WorkBoxProducer producer =
            currentWorking.workBoxProducer;


        if (producer == null)
        {
            Debug.LogWarning(
                currentWorking.gameObject.name +
                " : WorkBoxProducer가 연결되어 있지 않습니다.");

            FinishWork();

            return;
        }


        // 이미 최대 생산량이면 종료
        if (producer.IsFull)
        {
            FinishWork();

            return;
        }


        // =========================================
        // 성공률 판정
        // =========================================

        bool success =
            RollWorkSuccess();


        // 성공 → WorkBox
        // 실패 → FallBox
        producer.Produce(success);


        // =========================================
        // 최대 개수 도달 확인
        // =========================================

        if (producer.IsFull)
        {
            FinishWork();

            return;
        }


        // =========================================
        // 다음 박스를 위한 타이머 재시작
        // =========================================

        workTimer =
            GetWorkTime();
    }

    private void FinishWork()
    {
        State =
            EmployeeState.WalkingHome;


        if (returnPath != null &&
            returnPath.PointCount > 0)
        {
            MoveAlongPath(returnPath);
        }
        else
        {
            // 복귀 경로가 없으면 바로 Idle
            State =
                EmployeeState.Idle;

            currentWorking = null;

            workPath = null;
            returnPath = null;

            currentWorkType =
                WorkType.None;
        }
    }
}