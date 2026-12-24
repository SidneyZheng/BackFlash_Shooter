using UnityEngine;
using System;

public class TrainingStats : MonoBehaviour
{
    private int totalShots;
    private int totalHits;

    private const int PointsPerHit = 100;
    private const int PointsPerDodge = 200;

    private int flashAttempts;
    private int successfulDodges;

    public event Action OnStatsChanged;


    public int TotalShots
    {
        get 
        {
            return totalShots;
        }
    }
    public int TotalHits
    {
        get
        {
            return totalHits;
        }
    }
    
    public void RecordShot(bool isHit)
    {
        totalShots++;
        if (isHit)//shot successfully
            totalHits++;
        OnStatsChanged?.Invoke();
    }
    public float Accuracy
    {
        get
        {
            if (totalShots == 0)
                return 0f;

            return (float)totalHits / totalShots * 100;
        }    
    }
    public int Score
    {
        get
        {
            return totalHits * PointsPerHit + successfulDodges * PointsPerDodge;
        }
    }
    public void RecordFlash(bool dodged)
    {
        flashAttempts++;
        if (dodged)
            successfulDodges++;
        OnStatsChanged?.Invoke();
    }
    public float DodgeRate
    {
        get
        {
            if (flashAttempts == 0)
                return 0;
            return (float)successfulDodges / flashAttempts * 100;
        }
    }
    /*独立编写一个公开方法，满足以下要求。
    - 清空所有训练统计数据。
    - 保留计分规则。
    - 让 HUD 自动刷新。
    - 整个重置过程只发送一次事件通知。
    注意思考，Score、Accuracy 和 DodgeRate 是否需要手动清零？*/
    public void ResetStats()
    {
        totalShots = 0;
        totalHits = 0;
        flashAttempts = 0;
        successfulDodges = 0;
        OnStatsChanged?.Invoke();
    }
}