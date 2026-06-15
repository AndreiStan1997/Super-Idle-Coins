using UnityEngine;

public class MissionTokenShop : MonoBehaviour
{
    public enum RewardType
    {
        Yellow,
        Green,
        Blue,
        White,
        Red,
        Gems
    }

    public RewardType rewardType;

    public int tokenCost = 1;

    public void Buy()
    {
        CurrencyManager cm =
            CurrencyManager.Instance;

        if (cm.missionTokens < tokenCost)
            return;

        cm.missionTokens -= tokenCost;

        switch (rewardType)
        {
            case RewardType.Yellow:

                cm.yellowCoins +=
                    5000 *
                    cm.yellowPerMove *
                    cm.activeMultiplier;

                break;

            case RewardType.Green:

                cm.greenCoins +=
                    1000 *
                    cm.greenPerClick *
                    cm.activeMultiplier;

                break;

            case RewardType.Blue:

                cm.blueCoins +=
                    2000 *
                    cm.bluePerSecond *
                    cm.activeMultiplier;

                break;

            case RewardType.White:

                cm.whiteCoins += 1;

                cm.SaveWhiteCoins();

                break;

            case RewardType.Red:

                cm.redCoins += 1;

                cm.SaveRedCoins();

                break;

            case RewardType.Gems:

                cm.gems += 5;

                PlayerPrefs.SetFloat(
        "GEMS",
        (float)cm.gems
    );

    PlayerPrefs.Save();

                break;
        }

        cm.SaveMissionTokens();
    }
}