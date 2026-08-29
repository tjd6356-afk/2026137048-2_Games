using UnityEngine;

public class EmployeeStats : MonoBehaviour
{
    public enum StatGrade
    {
        Grade1 = 1,
        Grade2 = 2,
        Grade3 = 3,
        Grade4 = 4,
        Grade5 = 5
    }

    [Header("직원 스탯")]

    [Tooltip("용기 - 최대 체력")]
    public StatGrade courage = StatGrade.Grade1;

    [Tooltip("지혜 - 최대 정신력")]
    public StatGrade wisdom = StatGrade.Grade1;

    [Tooltip("절제 - 작업 속도 / 작업 성공률")]
    public StatGrade temperance = StatGrade.Grade1;

    [Tooltip("정의 - 이동 속도 / 공격 속도")]
    public StatGrade justice = StatGrade.Grade1;


    // =====================================================
    // 용기
    // =====================================================

    public float MaxHealth
    {
        get
        {
            switch (courage)
            {
                case StatGrade.Grade1:
                    return 100f;

                case StatGrade.Grade2:
                    return 120f;

                case StatGrade.Grade3:
                    return 140f;

                case StatGrade.Grade4:
                    return 170f;

                case StatGrade.Grade5:
                    return 200f;
            }

            return 100f;
        }
    }


    // =====================================================
    // 지혜
    // =====================================================

    public float MaxMental
    {
        get
        {
            switch (wisdom)
            {
                case StatGrade.Grade1:
                    return 100f;

                case StatGrade.Grade2:
                    return 120f;

                case StatGrade.Grade3:
                    return 140f;

                case StatGrade.Grade4:
                    return 170f;

                case StatGrade.Grade5:
                    return 200f;
            }

            return 100f;
        }
    }


    // =====================================================
    // 절제
    // 작업 시간 배율
    //
    // 값이 작을수록 빠르게 작업함
    // =====================================================

    public float WorkTimeMultiplier
    {
        get
        {
            switch (temperance)
            {
                case StatGrade.Grade1:
                    return 1.00f;

                case StatGrade.Grade2:
                    return 0.90f;

                case StatGrade.Grade3:
                    return 0.80f;

                case StatGrade.Grade4:
                    return 0.70f;

                case StatGrade.Grade5:
                    return 0.60f;
            }

            return 1f;
        }
    }


    // =====================================================
    // 절제
    // 작업 성공률
    //
    // 0 ~ 1
    // =====================================================

    public float WorkSuccessChance
    {
        get
        {
            switch (temperance)
            {
                case StatGrade.Grade1:
                    return 0.60f;

                case StatGrade.Grade2:
                    return 0.70f;

                case StatGrade.Grade3:
                    return 0.80f;

                case StatGrade.Grade4:
                    return 0.90f;

                case StatGrade.Grade5:
                    return 0.95f;
            }

            return 0.60f;
        }
    }


    // =====================================================
    // 정의
    // 이동 속도 배율
    // =====================================================

    public float MoveSpeedMultiplier
    {
        get
        {
            switch (justice)
            {
                case StatGrade.Grade1:
                    return 1.00f;

                case StatGrade.Grade2:
                    return 1.10f;

                case StatGrade.Grade3:
                    return 1.20f;

                case StatGrade.Grade4:
                    return 1.35f;

                case StatGrade.Grade5:
                    return 1.50f;
            }

            return 1f;
        }
    }


    // =====================================================
    // 정의
    // 공격 속도 배율
    // =====================================================

    public float AttackSpeedMultiplier
    {
        get
        {
            switch (justice)
            {
                case StatGrade.Grade1:
                    return 1.00f;

                case StatGrade.Grade2:
                    return 1.10f;

                case StatGrade.Grade3:
                    return 1.20f;

                case StatGrade.Grade4:
                    return 1.35f;

                case StatGrade.Grade5:
                    return 1.50f;
            }

            return 1f;
        }
    }
}