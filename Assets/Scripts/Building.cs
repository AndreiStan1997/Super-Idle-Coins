using UnityEngine;
using TMPro;

public class Building : MonoBehaviour
{
    public enum CurrencyType
    {
        Yellow,
        Green,
        Blue
    }

    public CurrencyType currencyType;

    public double baseCost = 10;
    public double costMultiplier = 1.15f;
    public double incomeIncrease = 1;

    int level = 0;

    public TMP_Text costText;
    public TMP_Text levelText;

    double CurrentCost => baseCost * Mathf.Pow((float)costMultiplier, level);

    void Update()
    {
        costText.text = NumberFormatter.Format(CurrentCost);
        levelText.text = "Lv." + level;
    }

    public void Buy()
    {
        CurrencyManager cm = CurrencyManager.Instance;

        switch (currencyType)
        {
            case CurrencyType.Yellow:

                if (cm.yellowCoins >= CurrentCost)
                {
                    cm.yellowCoins -= CurrentCost;
                    cm.yellowPerMove += incomeIncrease;
                    level++;
                }

                break;

            case CurrencyType.Green:

                if (cm.greenCoins >= CurrentCost)
                {
                    cm.greenCoins -= CurrentCost;
                    cm.greenPerClick += incomeIncrease;
                    level++;
                }

                break;

            case CurrencyType.Blue:

                if (cm.blueCoins >= CurrentCost)
                {
                    cm.blueCoins -= CurrentCost;
                    cm.bluePerSecond += incomeIncrease;
                    level++;
                }

                break;
        }
    }
}