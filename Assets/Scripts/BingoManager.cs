using UnityEngine;
using TMPro;

public class BingoManager : MonoBehaviour
{
    public TMP_Text resultText;

    public GameObject bingoPanel;

    public void Open()
    {
        bingoPanel.SetActive(true);
    }

    public void Close()
    {
        bingoPanel.SetActive(false);
    }

    public void PlayBingo()
    {
        CurrencyManager cm =
            CurrencyManager.Instance;

        if (cm.dice <= 0)
        {
            resultText.text =
                "No Dice!";
            return;
        }

        cm.dice--;
        cm.SaveDice();

        int roll =
            Random.Range(1, 101);

        double yellowReward =
            cm.yellowPerMove * 1000 * cm.activeMultiplier;

        double greenReward =
            cm.greenPerClick * 1000 * cm.activeMultiplier;

        double blueReward =
            cm.bluePerSecond * 1000 * cm.activeMultiplier;

        if (roll <= 40)
        {
            cm.gems += 100;
           PlayerPrefs.SetFloat("GEMS", (float)cm.gems);
    PlayerPrefs.Save();

            resultText.text =
                "+100 Gems";
        }
        else if (roll <= 70)
        {
            cm.yellowCoins += yellowReward;

            resultText.text =
                "+" +
                NumberFormatter.Format(yellowReward) +
                " Yellow Coins";
        }
        else if (roll <= 85)
        {
            cm.greenCoins += greenReward;

            resultText.text =
                "+" +
                NumberFormatter.Format(greenReward) +
                " Green Coins";
        }
        else if (roll <= 95)
        {
            cm.blueCoins += blueReward;

            resultText.text =
                "+" +
                NumberFormatter.Format(blueReward) +
                " Blue Coins";
        }
        else if (roll <= 99)
        {
            cm.redCoins += 1;
            cm.SaveRedCoins();

            resultText.text =
                "+1 Red Coin";
        }
        else
        {
            cm.gems += 1000;
            PlayerPrefs.SetFloat("GEMS", (float)cm.gems);
    PlayerPrefs.Save();

            resultText.text =
                "JACKPOT! +1000 Gems";
        }
    }
}