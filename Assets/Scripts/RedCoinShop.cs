using UnityEngine;

public class RedCoinShop : MonoBehaviour
{
    public enum RewardType
    {
        WhiteCoins,
        Gems
    }

    public RewardType rewardType;

    public double redCost = 1;

    public double rewardAmount = 1;

    public void Buy()
    {
        CurrencyManager cm = CurrencyManager.Instance;

        if (cm.redCoins < redCost)
            return;

        cm.redCoins -= redCost;

        switch (rewardType)
        {
            case RewardType.WhiteCoins:

                cm.whiteCoins += rewardAmount;
                cm.SaveWhiteCoins();

                break;

            case RewardType.Gems:

                cm.gems += rewardAmount;

                PlayerPrefs.SetFloat(
                    "GEMS",
                    (float)cm.gems
                );

                PlayerPrefs.Save();

                break;
        }

        cm.SaveRedCoins();
    }
}