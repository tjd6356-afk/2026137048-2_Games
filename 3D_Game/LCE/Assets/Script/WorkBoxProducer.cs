using System.Collections.Generic;
using UnityEngine;

public class WorkBoxProducer : MonoBehaviour
{
    [Header("생산 오브젝트")]

    [Tooltip("작업 성공 시 생성되는 WorkBox")]
    public GameObject workBoxPrefab;

    [Tooltip("작업 실패 시 생성되는 FallBox")]
    public GameObject fallBoxPrefab;

    [Tooltip("박스가 생성될 기준 위치")]
    public Transform spawnPoint;


    [Header("생산 설정")]

    [Tooltip("한 번의 작업에서 생성할 최대 박스 수")]
    public int maxWorkBox = 10;

    [Tooltip("박스를 위쪽으로 쌓을 간격")]
    public float boxSpacing = 0.6f;


    // 성공 + 실패를 포함한 전체 생산 결과
    private List<GameObject> producedBoxes =
        new List<GameObject>();


    // 성공한 WorkBox 개수
    private int successCount = 0;

    // 실패한 FallBox 개수
    private int failCount = 0;


    // =====================================================
    // 현재 전체 생산 개수
    // =====================================================

    public int CurrentWorkBoxCount
    {
        get
        {
            return producedBoxes.Count;
        }
    }


    // =====================================================
    // 최대 생산 개수
    // =====================================================

    public int MaxWorkBox
    {
        get
        {
            return maxWorkBox;
        }
    }


    // =====================================================
    // 성공 / 실패 개수
    // =====================================================

    public int SuccessCount
    {
        get
        {
            return successCount;
        }
    }


    public int FailCount
    {
        get
        {
            return failCount;
        }
    }


    // =====================================================
    // 최대 생산량에 도달했는가?
    // =====================================================

    public bool IsFull
    {
        get
        {
            return producedBoxes.Count >= maxWorkBox;
        }
    }


    // =====================================================
    // 생산 결과 생성
    // =====================================================

    public void Produce(bool success)
    {
        if (IsFull)
            return;


        if (spawnPoint == null)
        {
            Debug.LogWarning(
                gameObject.name +
                " : SpawnPoint가 연결되어 있지 않습니다.");

            return;
        }


        GameObject prefab;


        // -----------------------------------------
        // 성공 / 실패에 따라 생성할 프리팹 결정
        // -----------------------------------------

        if (success)
        {
            prefab = workBoxPrefab;
        }
        else
        {
            prefab = fallBoxPrefab;
        }


        if (prefab == null)
        {
            Debug.LogWarning(
                gameObject.name +
                " : 생성할 Prefab이 없습니다.");

            return;
        }


        int index = producedBoxes.Count;


        // -----------------------------------------
        // SpawnPoint에서 위쪽(Y+)으로 쌓기
        // -----------------------------------------

        Vector3 spawnPosition =
            spawnPoint.position +
            Vector3.up *
            (boxSpacing * index);


        GameObject newBox =
            Instantiate(
                prefab,
                spawnPosition,
                spawnPoint.rotation);


        // -----------------------------------------
        // 이름 설정
        // -----------------------------------------

        if (success)
        {
            successCount++;

            newBox.name =
                "WorkBox_" +
                successCount;
        }
        else
        {
            failCount++;

            newBox.name =
                "FallBox_" +
                failCount;
        }


        producedBoxes.Add(newBox);


        // -----------------------------------------
        // 디버그
        // -----------------------------------------

        if (success)
        {
            Debug.Log(
                gameObject.name +
                " : 작업 성공 / WorkBox 생성 " +
                CurrentWorkBoxCount +
                " / " +
                MaxWorkBox);
        }
        else
        {
            Debug.Log(
                gameObject.name +
                " : 작업 실패 / FallBox 생성 " +
                CurrentWorkBoxCount +
                " / " +
                MaxWorkBox);
        }
    }
}