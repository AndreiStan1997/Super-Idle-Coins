using UnityEngine;

public class WhiteCoinShop : MonoBehaviour
{
    public enum CurrencyType
    {
        Yellow,
        Green,
        Blue
    }

    public CurrencyType currencyType;

    public double whiteCost = 1;

    public double rewardAmount = 1000;

    public void Buy()
    {
        CurrencyManager cm = CurrencyManager.Instance;

        if (cm.whiteCoins < whiteCost)
            return;

        cm.whiteCoins -= whiteCost;

        switch (currencyType)
        {
            case CurrencyType.Yellow:
                cm.yellowCoins += rewardAmount;
                break;

            case CurrencyType.Green:
                cm.greenCoins += rewardAmount;
                break;

            case CurrencyType.Blue:
                cm.blueCoins += rewardAmount;
                break;
        }

        cm.SaveWhiteCoins();
    }
}