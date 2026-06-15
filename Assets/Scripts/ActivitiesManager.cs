using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class ActivitiesManager : MonoBehaviour
{
    public TMP_Text energyText;
    public TMP_Text resultText;
    public List<ActivityData> activities =
    new List<ActivityData>();

    void Update()
    {
        //energyText.text =
          //  " " +
            //CurrencyManager.Instance.energy +
            //"/" +
            //CurrencyManager.maxEnergy;
    }

    bool UseEnergy(int cost)
    {
        CurrencyManager cm =
            CurrencyManager.Instance;

        if (cm.energy < cost)
        {
            resultText.text =
                "Not enough Energy!";
            return false;
        }

        cm.energy -= cost;

        cm.SaveEnergy();

        return true;
    }

    /*public void GreenActivity()
    {
        if (!UseEnergy(5))
            return;

        CurrencyManager cm =
            CurrencyManager.Instance;

        double reward =
            cm.greenPerClick *
            cm.activeMultiplier *
            50;

        cm.greenCoins += reward;

        resultText.text =
            "+" +
            NumberFormatter.Format(reward) +
            " Green Coins";
    }

    public void YellowActivity()
    {
        if (!UseEnergy(10))
            return;

        CurrencyManager cm =
            CurrencyManager.Instance;

        double reward =
            cm.yellowPerMove *
            cm.activeMultiplier *
            500;

        cm.yellowCoins += reward;

        resultText.text =
            "+" +
            NumberFormatter.Format(reward) +
            " Yellow Coins";
    }

    public void BlueActivity()
    {
        if (!UseEnergy(15))
            return;

        CurrencyManager cm =
            CurrencyManager.Instance;

        double reward =
            cm.bluePerSecond *
            cm.activeMultiplier *
            1000;

        cm.blueCoins += reward;

        resultText.text =
            "+" +
            NumberFormatter.Format(reward) +
            " Blue Coins";
    }

    public void GemActivity()
    {
        if (!UseEnergy(25))
            return;

        CurrencyManager cm =
            CurrencyManager.Instance;

        int gems =
            Random.Range(1, 6);

        cm.gems += gems;

         PlayerPrefs.SetFloat("GEMS", (float)cm.gems);
    PlayerPrefs.Save();

        resultText.text =
            "+" +
            gems +
            " Gems";
    } */

    public void DoActivity(int index)
{
    if (index < 0 ||
        index >= activities.Count)
        return;

    ActivityData activity =
        activities[index];

    CurrencyManager cm =
        CurrencyManager.Instance;

    if (cm.energy < activity.energyCost)
    {
        resultText.text =
            "Not enough Energy!";
        return;
    }

    cm.energy -= activity.energyCost;
    cm.SaveEnergy();

    double reward =
        activity.rewardAmount;

    switch (activity.rewardType)
    {
        case ActivityRewardType.Yellow:

            if (activity.scaleWithIncome)
            {
                reward =
                    cm.yellowPerMove *
                    cm.activeMultiplier *
                    activity.rewardAmount;
            }

            cm.yellowCoins += reward;

            resultText.text =
                "+" +
                NumberFormatter.Format(reward) +
                " Yellow Coins";

            break;

        case ActivityRewardType.Green:

            if (activity.scaleWithIncome)
            {
                reward =
                    cm.greenPerClick *
                    cm.activeMultiplier *
                    activity.rewardAmount;
            }

            cm.greenCoins += reward;

            resultText.text =
                "+" +
                NumberFormatter.Format(reward) +
                " Green Coins";

            break;

        case ActivityRewardType.Blue:

            if (activity.scaleWithIncome)
            {
                reward =
                    cm.bluePerSecond *
                    cm.activeMultiplier *
                    activity.rewardAmount;
            }

            cm.blueCoins += reward;

            resultText.text =
                "+" +
                NumberFormatter.Format(reward) +
                " Blue Coins";

            break;

        case ActivityRewardType.Gems:

            cm.gems += reward;

            PlayerPrefs.SetFloat(
                "GEMS",
                (float)cm.gems
            );

            PlayerPrefs.Save();

            resultText.text =
                "+" +
                NumberFormatter.Format(reward) +
                " Gems";

            break;

        case ActivityRewardType.WhiteCoin:

            cm.whiteCoins += reward;

            cm.SaveWhiteCoins();

            resultText.text =
                "+" +
                NumberFormatter.Format(reward) +
                " White Coins";

            break;

        case ActivityRewardType.RedCoin:

            cm.redCoins += reward;

            cm.SaveRedCoins();

            resultText.text =
                "+" +
                NumberFormatter.Format(reward) +
                " Red Coins";

            break;

        case ActivityRewardType.MissionToken:

            cm.missionTokens +=
                (int)reward;

            cm.SaveMissionTokens();

            resultText.text =
                "+" +
                (int)reward +
                " Mission Tokens";

            break;

        case ActivityRewardType.FusionShard:

            cm.fusionShards +=
                (int)reward;

            cm.SaveFusionShards();

            resultText.text =
                "+" +
                (int)reward +
                " Fusion Shards";

            break;
    }
}

    public GameObject activitiesPanel;

public void Open()
{
    activitiesPanel.SetActive(true);
}

public void Close()
{
    activitiesPanel.SetActive(false);
}

public void RefillEnergy()
{
    CurrencyManager cm =
        CurrencyManager.Instance;

    if (cm.gems < 200)
    {
        resultText.text =
            "Not enough Gems!";
        return;
    }

    if (cm.energy >=
        CurrencyManager.maxEnergy)
    {
        resultText.text =
            "Energy already full!";
        return;
    }

    cm.gems -= 200;

    cm.energy =
        CurrencyManager.maxEnergy;

     PlayerPrefs.SetFloat("GEMS", (float)cm.gems);
    PlayerPrefs.Save();
    cm.SaveEnergy();

    resultText.text =
        " Energy Refilled!";
}
}