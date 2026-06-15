using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class MysteryCrateManager : MonoBehaviour
{
    [Header("Crates")]
    public List<MysteryCrateData> crates =
        new List<MysteryCrateData>();

    [Header("UI")]
    public TMP_Text resultText;

    public GameObject cratePanel;

        public void Open()
    {
        cratePanel.SetActive(true);
    }

    public void Close()
    {
        cratePanel.SetActive(false);
    }

        public void OpenCrate(int index)
    {
        if (index < 0 ||
            index >= crates.Count)
            return;

        MysteryCrateData crate =
            crates[index];

        CurrencyManager cm =
            CurrencyManager.Instance;

        if (cm.dollars <
            crate.dollarCost)
        {
            resultText.text =
                "Not enough Dollars!";
            return;
        }

        cm.dollars -=
            crate.dollarCost;

        cm.SaveDollars();

        double reward =
            Random.Range(
                (float)crate.minReward,
                (float)crate.maxReward
            );

                    switch (crate.rewardType)
        {
            case ActivityRewardType.Gems:

                cm.gems += reward;
                PlayerPrefs.SetFloat("GEMS", (float)cm.gems);
    PlayerPrefs.Save();

                resultText.text =
                    "+" +
                    NumberFormatter.Format(reward) +
                    " Gems";

                break;

                            case ActivityRewardType.Dice:

                cm.dice +=
                    Mathf.RoundToInt(
                        (float)reward
                    );

                cm.SaveDice();

                resultText.text =
                    "+" +
                    reward +
                    " Dice";

                break;

                            case ActivityRewardType.RedCoin:

                cm.redCoins += reward;

                cm.SaveRedCoins();

                resultText.text =
                    "+" +
                    reward +
                    " Red Coins";

                break;

                            case ActivityRewardType.WhiteCoin:

                cm.whiteCoins += reward;

                cm.SaveWhiteCoins();

                resultText.text =
                    "+" +
                    reward +
                    " White Coins";

                break;

                            case ActivityRewardType.Yellow:
            {
                double amount =
                    cm.yellowPerMove *
                    reward *
                    cm.activeMultiplier;

                cm.yellowCoins += amount;

                resultText.text =
                    "+" +
                    NumberFormatter.Format(amount) +
                    " Yellow";

                break;
            }

                        case ActivityRewardType.Green:
            {
                double amount =
                    cm.greenPerClick *
                    reward *
                    cm.activeMultiplier;

                cm.greenCoins += amount;

                resultText.text =
                    "+" +
                    NumberFormatter.Format(amount) +
                    " Green";

                break;
            }

                        case ActivityRewardType.Blue:
            {
                double amount =
                    cm.bluePerSecond *
                    reward *
                    cm.activeMultiplier;

                cm.blueCoins += amount;

                resultText.text =
                    "+" +
                    NumberFormatter.Format(amount) +
                    " Blue";

                break;
            }
        }
    }
}