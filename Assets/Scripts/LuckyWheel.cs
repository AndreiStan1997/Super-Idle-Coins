using UnityEngine;
using TMPro;
using System.Collections;

public class LuckyWheel : MonoBehaviour
{
    public RectTransform wheel;
    public TMP_Text resultText;
    public UnityEngine.UI.Button spinButton;

    bool spinning;

    float[] rewardsAngle = new float[]
    {
        0,    // Gems
        60,   // White coins
        120,  // Red coins
        180,  // Green coins x bonus
        240,  // Blue coins x bonus
        300   // Big jackpot
    };

    public void Spin()
{
    if (spinning)
        return;

    CurrencyManager cm = CurrencyManager.Instance;

    if (cm.redCoins < 20)
    {
        resultText.text = "Not enough Red Coins!";
        return;
    }

    cm.redCoins -= 20;
    cm.SaveRedCoins();

    StartCoroutine(SpinRoutine());
}

    IEnumerator SpinRoutine()
    {
        spinning = true;
        spinButton.interactable = false;

        int index = Random.Range(0, rewardsAngle.Length);
        float targetAngle = 360f * 5 + rewardsAngle[index];

        float startAngle = wheel.eulerAngles.z;
        float duration = 3f;
        float t = 0;

        while (t < 1)
        {
            t += Time.deltaTime / duration;

            float angle = Mathf.Lerp(startAngle, targetAngle, EaseOut(t));

            wheel.eulerAngles = new Vector3(0, 0, angle);

            yield return null;
        }

        GiveReward(index);

        spinning = false;
        spinButton.interactable = true;
    }

    float EaseOut(float t)
    {
        return 1 - Mathf.Pow(1 - t, 3);
    }

    void GiveReward(int index)
    {
        CurrencyManager cm = CurrencyManager.Instance;

        double reward = 0;

        switch (index)
        {
            case 0:
                cm.gems += 5;
                reward = 5;
                resultText.text = "+5 Gems!";
                break;

            case 1:
                cm.whiteCoins += 10;
                reward = 10;
                resultText.text = "+10 White Coins!";
                cm.SaveWhiteCoins();
                break;

            case 2:
                cm.redCoins += 10;
                reward = 10;
                resultText.text = "+10 Red Coins!";
                cm.SaveRedCoins();
                break;

            case 3:
                reward = cm.greenPerClick * 5000 * cm.activeMultiplier;
                cm.greenCoins += reward;
                resultText.text = "+Green Boost!";
                break;

            case 4:
                reward = cm.bluePerSecond * 5000 * cm.activeMultiplier;
                cm.blueCoins += reward;
                resultText.text = "+Blue Boost!";
                break;

            case 5:
                reward = cm.greenPerClick * 10000 * cm.activeMultiplier;
                cm.greenCoins += reward;
                resultText.text = "JACKPOT!";
                break;
        }
    }
}