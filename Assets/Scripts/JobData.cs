using System;

[Serializable]
public class JobData
{
    public string jobName;

    public float duration;

    public ActivityRewardType rewardType;

    public double rewardAmount;

    public bool scaleWithIncome;
}