using System;

[Serializable]
public class ActivityData
{
    public string activityName;

    public int energyCost;

    public ActivityRewardType rewardType;

    public double rewardAmount;

    public bool scaleWithIncome;
}