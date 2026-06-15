using UnityEngine;
using TMPro;

public class RiskRewardGame : MonoBehaviour
{
    public TMP_Text rewardText;

    int currentReward;
    bool active;
    public GameObject panel;

    public void StartGame()
    {
        CurrencyManager cm =
            CurrencyManager.Instance;

        if (cm.redCoins < 10)
        {
            rewardText.text =
                "Need 10 Red Coins";
            return;
        }

        cm.redCoins -= 10;
        cm.SaveRedCoins();

        currentReward = 50;

        active = true;

        rewardText.text =
            "Current Reward: " +
            currentReward +
            " Gems";
    }

    public void Risk()
    {
        if (!active)
            return;

        bool success =
            Random.value < 0.5f;

        if (success)
        {
            currentReward *= 2;

            rewardText.text =
                "SUCCESS!\nReward: " +
                currentReward +
                " Gems";
        }
        else
        {
            rewardText.text =
                "LOST EVERYTHING";

            currentReward = 0;

            active = false;
        }
    }

    public void CashOut()
    {
        if (!active)
            return;

        CurrencyManager cm =
            CurrencyManager.Instance;

        cm.gems += currentReward;
        PlayerPrefs.SetFloat("GEMS", (float)cm.gems);
    PlayerPrefs.Save();

        rewardText.text =
            "Cashed Out!\n+" +
            currentReward +
            " Gems";

        active = false;
    }
    public void Open()
{
    panel.SetActive(true);

    rewardText.text = "";

    active = false;
    currentReward = 0;
}
public void Close()
{
    panel.SetActive(false);
}
}