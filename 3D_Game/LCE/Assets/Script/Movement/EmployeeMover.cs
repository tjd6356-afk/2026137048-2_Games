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

    public EmployeeState State { get; private set; }
        = EmployeeState.Idle;

    private WaypointPath workPath;
    private WaypointPath returnPath;

    private float workTimer;

    private WorkingClickable currentWorking;

    public WorkingClickable CurrentWorking
    {
        get
        {
            return currentWorking;
        }
    }

    private EmployeeStats stats;

    private WorkType currentWorkType =
        WorkType.None;


    private void Awake()
    {
        stats =
            GetComponent<EmployeeStats>();
    }


    void Update()
    {
        switch (State)
        {
            case EmployeeState.Idle:

                break;


            case EmployeeState.WalkingToWork:

                Move();

                // Move() 안에서 경로가 끝날 수 있으므로
                // 아직 이동 중일 때만 회전
                if (IsMoving)
                {
                    Rotate();
                }

                break;


            case EmployeeState.Working:

                workTimer -=
                    Time.deltaTime;

                if (workTimer <= 0f)
                {
                    ProduceOneBox();
                }

                break;


            case EmployeeState.WalkingHome:

                Move();

                // 마찬가지로 경로가 끝난 뒤
                // Rotate가 실행되지 않도록 방지
                if (IsMoving)
                {
                    Rotate();
                }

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


    // =====================================================
    // 경로 이동 시작
    // =====================================================

    public void MoveAlongPath(
        WaypointPath path)
    {
        if (path == null)
        {
            Debug.LogWarning(
                gameObject.name +
                " : 이동할 WaypointPath가 없습니다.");

            return;
        }


        if (path.PointCount == 0)
        {
            Debug.LogWarning(
                path.gameObject.name +
                " : Waypoint가 하나도 없습니다.");

            return;
        }


        currentPath = path;

        currentPointIndex = 0;

        IsMoving = true;

        OnPathFinished = null;
    }


    // =====================================================
    // 작업 시작
    // =====================================================

    public void StartWork(
        WorkingClickable working,
        WorkType type)
    {
        if (working == null)
            return;


        currentWorking =
            working;

        currentWorkType =
            type;


        workPath =
            working.workPath;

        returnPath =
            working.returnPath;


        State =
            EmployeeState.WalkingToWork;


        MoveAlongPath(
            workPath);
    }


    // =====================================================
    // 이동
    // =====================================================

    private void Move()
    {
        if (currentPath == null)
        {
            Debug.LogWarning(
                gameObject.name +
                " : currentPath가 null입니다.");

            Stop();

            return;
        }


        if (currentPointIndex < 0 ||
            currentPointIndex >=
            currentPath.PointCount)
        {
            Stop();

            return;
        }


        Transform target =
            currentPath.GetPoint(
                currentPointIndex);


        if (target == null)
        {
            Stop();

            return;
        }


        Vector3 direction =
            (
                target.position -
                transform.position
            ).normalized;


        // ===============================
        // 정의 스탯에 따른 이동 속도
        // ===============================

        float finalMoveSpeed =
            moveSpeed;


        if (stats != null)
        {
            finalMoveSpeed *=
                stats.MoveSpeedMultiplier;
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


            if (currentPointIndex >=
                currentPath.PointCount)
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


    // =====================================================
    // 회전
    // =====================================================

    private void Rotate()
    {
        if (currentPath == null)
            return;


        if (currentPointIndex < 0 ||
            currentPointIndex >=
            currentPath.PointCount)
            return;


        Transform target =
            currentPath.GetPoint(
                currentPointIndex);


        if (target == null)
            return;


        Vector3 direction =
            target.position -
            transform.position;


        // 위아래 회전 방지
        direction.y = 0f;


        if (direction.sqrMagnitude <
            0.0001f)
            return;


        Quaternion targetRotation =
            Quaternion.LookRotation(
                direction);


        transform.rotation =
            Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed *
                Time.deltaTime);
    }


    // =====================================================
    // 경로 종료
    // =====================================================

    public void Stop()
    {
        IsMoving = false;


        switch (State)
        {
            case EmployeeState.WalkingToWork:

                State =
                    EmployeeState.Working;


                // 첫 생산 타이머 시작
                workTimer =
                    GetWorkTime();

                break;


            case EmployeeState.WalkingHome:

                State =
                    EmployeeState.Idle;


                currentWorking =
                    null;

                currentPath =
                    null;

                workPath =
                    null;

                returnPath =
                    null;

                currentWorkType =
                    WorkType.None;

                break;
        }


        OnPathFinished?.Invoke();
    }


    // =====================================================
    // 작업 시간 계산
    // =====================================================

    private float GetWorkTime()
    {
        if (currentWorking == null)
            return 1f;


        float baseTime =
            currentWorking.workTime;


        if (stats == null)
            return baseTime;


        return
            baseTime *
            stats.WorkTimeMultiplier;
    }


    // =====================================================
    // 작업 성공률 판정
    // =====================================================

    private bool RollWorkSuccess()
    {
        if (stats == null)
            return true;


        float randomValue =
            UnityEngine.Random.value;


        return
            randomValue <=
            stats.WorkSuccessChance;
    }


    // =====================================================
    // 박스 하나 생산
    // =====================================================

    private void ProduceOneBox()
    {
        if (currentWorking == null)
        {
            FinishWork();

            return;
        }


        WorkBoxProducer producer =
            currentWorking
                .workBoxProducer;


        if (producer == null)
        {
            Debug.LogWarning(
                currentWorking.gameObject.name +
                " : WorkBoxProducer가 연결되어 있지 않습니다.");


            FinishWork();

            return;
        }


        // 이미 최대 생산량이면 종료
        if (producer.IsProductionComplete)
        {
            FinishWork();
            return;
        }


        // ===============================
        // 작업 성공률 판정
        // ===============================

        bool success =
            RollWorkSuccess();


        // 성공 → WorkBox
        // 실패 → FallBox
        producer.Produce(
            success);


        // ===============================
        // 최대 생산량 도달
        // ===============================

        if (producer.IsProductionComplete)
        {
            FinishWork();
            return;
        }


        // ===============================
        // 다음 생산까지 다시 대기
        // ===============================

        workTimer =
            GetWorkTime();
    }


    // =====================================================
    // 작업 종료
    // =====================================================

    private void FinishWork()
    {
        State =
            EmployeeState.WalkingHome;


        if (returnPath != null &&
            returnPath.PointCount > 0)
        {
            MoveAlongPath(
                returnPath);
        }
        else
        {
            State =
                EmployeeState.Idle;


            currentWorking =
                null;

            currentPath =
                null;

            workPath =
                null;

            returnPath =
                null;

            currentWorkType =
                WorkType.None;
        }
    }


    // =====================================================
    // Gizmo
    // =====================================================

    private void OnDrawGizmosSelected()
    {
        if (!drawTarget)
            return;


        if (currentPath == null)
            return;


        if (!IsMoving)
            return;


        if (currentPointIndex < 0 ||
            currentPointIndex >=
            currentPath.PointCount)
            return;


        Transform target =
            currentPath.GetPoint(
                currentPointIndex);


        if (target == null)
            return;


        Gizmos.color =
            Color.red;


        Gizmos.DrawLine(
            transform.position,
            target.position);
    }
}