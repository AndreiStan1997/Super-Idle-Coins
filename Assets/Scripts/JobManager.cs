using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;

public class JobManager : MonoBehaviour
{
    [Header("Jobs")]
    public List<JobData> jobs =
        new List<JobData>();

    [Header("UI")]
    public TMP_Text jobNameText;
    public TMP_Text timerText;
    public TMP_Text rewardText;
    public TMP_Text resultText;

    public Button startButton;
    public Button claimButton;

    public GameObject jobsPanel;

    JobData currentJob;

    bool jobRunning;
    bool jobFinished;
    public double rerollCost = 10; // ex: 1 Gem sau 10 Energy

    float timer;

    void Start()
    {
        GenerateJob();

        claimButton.interactable = false;
    }

    void Update()
    {
        if (!jobRunning)
            return;

        timer -= Time.deltaTime;

        timerText.text =
            Mathf.CeilToInt(timer) + "s";

        if (timer <= 0)
        {
            CompleteJob();
        }
    }

    void GenerateJob()
    {
        if (jobs.Count == 0)
            return;

        currentJob =
            jobs[Random.Range(0, jobs.Count)];

        jobNameText.text =
            currentJob.jobName;

        rewardText.text =
            GetRewardDescription();

        timerText.text =
            Mathf.RoundToInt(
                currentJob.duration
            ) + "s";
    }

    string GetRewardDescription()
    {
        return
            currentJob.rewardAmount +
            " " +
            currentJob.rewardType;
    }

    public void StartJob()
    {
        if (jobRunning)
            return;

        timer =
            currentJob.duration;

        jobRunning = true;
        jobFinished = false;

        startButton.interactable = false;

        resultText.text =
            "Job Started!";
    }

    void CompleteJob()
    {
        jobRunning = false;
        jobFinished = true;

        timerText.text =
            "COMPLETE";

        claimButton.interactable = true;

        resultText.text =
            "Job Finished!";
    }

    public void ClaimReward()
    {
        if (!jobFinished)
            return;

        CurrencyManager cm =
            CurrencyManager.Instance;

        double reward =
            currentJob.rewardAmount;

        switch (currentJob.rewardType)
        {
            case ActivityRewardType.Yellow:

                if (currentJob.scaleWithIncome)
                {
                    reward =
                        cm.yellowPerMove *
                        cm.activeMultiplier *
                        currentJob.rewardAmount;
                }

                cm.yellowCoins += reward;

                resultText.text =
                    "+" +
                    NumberFormatter.Format(reward) +
                    " Yellow Coins";

                break;

            case ActivityRewardType.Green:

                if (currentJob.scaleWithIncome)
                {
                    reward =
                        cm.greenPerClick *
                        cm.activeMultiplier *
                        currentJob.rewardAmount;
                }

                cm.greenCoins += reward;

                resultText.text =
                    "+" +
                    NumberFormatter.Format(reward) +
                    " Green Coins";

                break;

            case ActivityRewardType.Blue:

                if (currentJob.scaleWithIncome)
                {
                    reward =
                        cm.bluePerSecond *
                        cm.activeMultiplier *
                        currentJob.rewardAmount;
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

        jobFinished = false;

        claimButton.interactable = false;
        startButton.interactable = true;

        GenerateJob();
    }

    public void RerollJob()
{
    CurrencyManager cm =
        CurrencyManager.Instance;

    // exemplu: cost în Gems
    if (cm.gems < rerollCost)
    {
        resultText.text =
            "Not enough Gems!";
        return;
    }

    cm.gems -= rerollCost;
    PlayerPrefs.SetFloat("GEMS", (float)cm.gems);
    PlayerPrefs.Save();

    GenerateJob();

    resultText.text =
        "Job rerolled!";
}

    public void Open()
    {
        jobsPanel.SetActive(true);
    }

    public void Close()
    {
        jobsPanel.SetActive(false);
    }
}