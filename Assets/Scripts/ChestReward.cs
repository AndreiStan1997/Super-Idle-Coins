using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ChestReward : MonoBehaviour
{
    [Header("Timer")]
    public float cooldown = 300f; // 5 minute

    [Header("UI")]
    public Button chestButton;
    public Slider progressSlider;
    public TMP_Text timerText;
    public TMP_Text rewardText;

    float currentTime;
    bool ready;

    void Start()
    {
        currentTime = 0;

        chestButton.interactable = false;

        progressSlider.maxValue = cooldown;
        progressSlider.value = 0;

        if(rewardText != null)
            rewardText.text = "";
    }

    void Update()
    {
        if (ready)
            return;

        currentTime += Time.deltaTime;

        progressSlider.value = currentTime;

        float remaining = cooldown - currentTime;

        timerText.text =
            Mathf.CeilToInt(Mathf.Max(0, remaining)) + "s";

        if (currentTime >= cooldown)
        {
            ready = true;

            chestButton.interactable = true;

            timerText.text = "READY!";
        }
    }

    public void ClaimReward()
    {
        if (!ready)
            return;

        CurrencyManager cm = CurrencyManager.Instance;

        int reward = Random.Range(0, 6);

        string rewardMessage = "";

        switch (reward)
        {
            case 0:
    cm.gems += 50;

    PlayerPrefs.SetFloat(
        "GEMS",
        (float)cm.gems
    );

    PlayerPrefs.Save();

    rewardMessage = "+50 Gems";
    break;

            case 1:
                cm.whiteCoins += 60;
                cm.SaveWhiteCoins();
                rewardMessage = "+60 White Coins";
                break;

            case 2:
                cm.redCoins += 40;
                cm.SaveRedCoins();
                rewardMessage = "+40 Red Coins";
                break;

            case 3:
            {
                double amount =
                    10000 * cm.yellowPerMove * cm.activeMultiplier;

                cm.yellowCoins += amount;

                rewardMessage =
                    "+" +
                    NumberFormatter.Format(amount) +
                    " Yellow";
                break;
            }

            case 4:
            {
                double amount =
                    10000 * cm.greenPerClick * cm.activeMultiplier;

                cm.greenCoins += amount;

                rewardMessage =
                    "+" +
                    NumberFormatter.Format(amount) +
                    " Green";
                break;
            }

            case 5:
            {
                double amount =
                    10000 * cm.bluePerSecond * cm.activeMultiplier;

                cm.blueCoins += amount;

                rewardMessage =
                    "+" +
                    NumberFormatter.Format(amount) +
                    " Blue";
                break;
            }
        }

        if (rewardText != null)
            rewardText.text = rewardMessage;

        ResetChest();
    }

    void ResetChest()
    {
        currentTime = 0;

        ready = false;

        chestButton.interactable = false;

        progressSlider.value = 0;
    }
}