using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;

public class ExpeditionManager : MonoBehaviour
{
    public static ExpeditionManager Instance;

    void Awake()
    {
        Instance = this;
    }

    [Header("Expeditions")]
    public List<ExpeditionData> expeditions =
        new List<ExpeditionData>();

        [Header("UI")]
    public TMP_Text expeditionNameText;
    public TMP_Text timerText;
    public TMP_Text resultText;

    public Button claimButton;

    public GameObject expeditionPanel;
        bool expeditionRunning;
    bool expeditionFinished;

    float timer;

    ExpeditionData currentExpedition;

    void Start()
{
    claimButton.interactable = false;
}

    void Update()
{
    if (!expeditionRunning)
        return;

    timer -= Time.deltaTime;

    timerText.text =
        Mathf.CeilToInt(timer) + "s";

    if (timer <= 0)
    {
        FinishExpedition();
    }
}

    public void StartExpedition(int index)
{
    if (expeditionRunning)
    {
        resultText.text =
            "Expedition already running!";
        return;
    }

    if (index < 0 ||
        index >= expeditions.Count)
        return;

    ExpeditionData expedition =
        expeditions[index];

    CurrencyManager cm =
        CurrencyManager.Instance;

    if (cm.dollars <
        expedition.dollarCost)
    {
        resultText.text =
            "Not enough Dollars!";
        return;
    }

    cm.dollars -=
        expedition.dollarCost;

    cm.SaveDollars();

    currentExpedition =
        expedition;

    timer =
        expedition.duration;

    expeditionRunning = true;
    expeditionFinished = false;

    expeditionNameText.text =
        expedition.expeditionName;

    resultText.text =
        "Expedition Started!";
}

    void FinishExpedition()
{
    expeditionRunning = false;
    expeditionFinished = true;

    timerText.text =
        "COMPLETE";

    claimButton.interactable =
        true;

    resultText.text =
        "Expedition Returned!";
}

    public void ClaimReward()
{
    if (!expeditionFinished)
        return;

    CurrencyManager cm =
        CurrencyManager.Instance;

    switch (
        currentExpedition.rewardType
    )
    {
                case ActivityRewardType.Gems:

            cm.gems +=
                currentExpedition.rewardAmount;

             PlayerPrefs.SetFloat("GEMS", (float)cm.gems);
    PlayerPrefs.Save();

            resultText.text =
                "+" +
                currentExpedition.rewardAmount +
                " Gems";

            break;

                    case ActivityRewardType.RedCoin:

            cm.redCoins +=
                currentExpedition.rewardAmount;

            cm.SaveRedCoins();

            resultText.text =
                "+" +
                currentExpedition.rewardAmount +
                " Red Coins";

            break;

                    case ActivityRewardType.WhiteCoin:

            cm.whiteCoins +=
                currentExpedition.rewardAmount;

            cm.SaveWhiteCoins();

            resultText.text =
                "+" +
                currentExpedition.rewardAmount +
                " White Coins";

            break;

                    case ActivityRewardType.Yellow:
        {
            double reward =
                cm.yellowPerMove *
                currentExpedition.rewardAmount *
                cm.activeMultiplier;

            cm.yellowCoins += reward;

            resultText.text =
                "+" +
                NumberFormatter.Format(reward) +
                " Yellow";

            break;
        }

                case ActivityRewardType.Green:
        {
            double reward =
                cm.greenPerClick *
                currentExpedition.rewardAmount *
                cm.activeMultiplier;

            cm.greenCoins += reward;

            resultText.text =
                "+" +
                NumberFormatter.Format(reward) +
                " Green";

            break;
        }

                case ActivityRewardType.Blue:
        {
            double reward =
                cm.bluePerSecond *
                currentExpedition.rewardAmount *
                cm.activeMultiplier;

            cm.blueCoins += reward;

            resultText.text =
                "+" +
                NumberFormatter.Format(reward) +
                " Blue";

            break;
        }

                case ActivityRewardType.Dice:

            cm.dice +=
                (int)currentExpedition.rewardAmount;

            cm.SaveDice();

            resultText.text =
                "+" +
                currentExpedition.rewardAmount +
                " Dice";

            break;

                }

    expeditionFinished = false;

    claimButton.interactable =
        false;

    expeditionNameText.text = "";
    timerText.text = "";
}

    public void Open()
{
    expeditionPanel.SetActive(true);
}

public void Close()
{
    expeditionPanel.SetActive(false);
}

}