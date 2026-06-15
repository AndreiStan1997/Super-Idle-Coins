using UnityEngine;
using TMPro;

public class TimeWarpButton : MonoBehaviour
{
    [Header("Settings")]
    public int hours = 1;

    public double whiteCostPerHour = 150;

    [Header("UI")]
    public TMP_Text infoText;

    void Start()
    {
        UpdateUI();
    }

    void UpdateUI()
    {
        double cost = hours * whiteCostPerHour;

        infoText.text =
            hours + "h\n" +
            NumberFormatter.Format(cost) +
            " White";
    }

    public void Buy()
    {
        CurrencyManager cm = CurrencyManager.Instance;

        double cost = hours * whiteCostPerHour;

        if (cm.whiteCoins < cost)
            return;

        cm.whiteCoins -= cost;

        cm.SaveWhiteCoins();

        double blueIncomePerSecond =
            cm.bluePerSecond *
            cm.activeMultiplier;

        if (cm.idleBonusActive)
            blueIncomePerSecond *= cm.idleBlueMultiplier;

        double reward =
            blueIncomePerSecond *
            hours *
            3600;

        cm.blueCoins += reward;

        Debug.Log(
            "Time Warp +" +
            NumberFormatter.Format(reward) +
            " Blue Coins"
        );
    }
}