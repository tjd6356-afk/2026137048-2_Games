using System.Collections.Generic;
using UnityEngine;

public class WorkBoxProducer : MonoBehaviour
{
    [Header("생산 오브젝트")]

    [Tooltip("작업 성공 시 생성되는 WorkBox")]
    public GameObject workBoxPrefab;

    [Tooltip("작업 실패 시 생성되는 FallBox")]
    public GameObject fallBoxPrefab;

    [Tooltip("박스가 생성될 위치")]
    public Transform spawnPoint;


    [Header("생산 설정")]

    [Tooltip("한 번의 작업에서 실행되는 최대 생산 횟수")]
    public int maxProductionCount = 10;

    [Tooltip("박스가 위쪽으로 쌓이는 간격")]
    public float boxSpacing = 0.5f;


    // =====================================================
    // 생산된 오브젝트
    // =====================================================

    private List<GameObject> producedBoxes =
        new List<GameObject>();


    // 성공한 WorkBox 개수
    private int workBoxCount = 0;

    // 실패한 FallBox 개수
    private int fallBoxCount = 0;

    // 성공 + 실패를 합친 전체 생산 횟수
    private int totalProducedCount = 0;


    // =====================================================
    // 외부에서 읽을 값
    // =====================================================

    public int CurrentWorkBoxCount
    {
        get
        {
            return workBoxCount;
        }
    }


    public int CurrentFallBoxCount
    {
        get
        {
            return fallBoxCount;
        }
    }


    public int TotalProducedCount
    {
        get
        {
            return totalProducedCount;
        }
    }


    public int MaxProductionCount
    {
        get
        {
            return maxProductionCount;
        }
    }


    // 기존 UI 호환용
    public int MaxWorkBox
    {
        get
        {
            return maxProductionCount;
        }
    }


    // =====================================================
    // 작업 완료 여부
    //
    // 중요:
    // WorkBox 개수가 아니라
    // 성공 + 실패 전체 횟수로 판단
    // =====================================================

    public bool IsProductionComplete
    {
        get
        {
            return
                totalProducedCount >=
                maxProductionCount;
        }
    }


    // =====================================================
    // 하나 생산
    // =====================================================

    public void Produce(bool success)
    {
        // 이미 최대 생산 횟수에 도달
        if (IsProductionComplete)
            return;


        if (spawnPoint == null)
        {
            Debug.LogWarning(
                gameObject.name +
                " : Spawn Point가 연결되지 않았습니다.");

            return;
        }


        GameObject prefab;


        // =================================================
        // 성공 / 실패에 따라 프리팹 선택
        // =================================================

        if (success)
        {
            prefab =
                workBoxPrefab;
        }
        else
        {
            prefab =
                fallBoxPrefab;
        }


        if (prefab == null)
        {
            Debug.LogWarning(
                gameObject.name +
                " : 생성할 Prefab이 연결되지 않았습니다.");

            return;
        }


        // =================================================
        // 현재까지 생산한 전체 개수를 이용해
        // 위쪽으로 순서대로 쌓음
        // =================================================

        int index =
            totalProducedCount;


        Vector3 spawnPosition =
            spawnPoint.position +
            Vector3.up *
            (boxSpacing * index);


        GameObject newBox =
            Instantiate(
                prefab,
                spawnPosition,
                spawnPoint.rotation);


        // =================================================
        // 성공 / 실패 카운트
        // =================================================

        if (success)
        {
            workBoxCount++;

            newBox.name =
                "WorkBox_" +
                workBoxCount;
        }
        else
        {
            fallBoxCount++;

            newBox.name =
                "FallBox_" +
                fallBoxCount;
        }


        // 성공이든 실패든
        // 작업 자체는 한 번 수행했으므로 +1
        totalProducedCount++;


        producedBoxes.Add(
            newBox);


        // =================================================
        // 확인용 로그
        // =================================================

        Debug.Log(
            gameObject.name +
            " 생산 결과 | " +
            "WorkBox : " +
            workBoxCount +
            " | FallBox : " +
            fallBoxCount +
            " | 전체 : " +
            totalProducedCount +
            " / " +
            maxProductionCount);
    }
}