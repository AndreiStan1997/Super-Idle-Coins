using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class SpeedClickGame : MonoBehaviour
{
    public TMP_Text timerText;
    public TMP_Text scoreText;
    public TMP_Text resultText;

    public Button startButton;
    public Button clickButton;

    bool gameRunning;

    int clicks;
    float timeLeft;

    public void StartGame()
    {
        if (gameRunning)
            return;

        gameRunning = true;

        clicks = 0;
        timeLeft = 10f;

        scoreText.text = "0";
        resultText.text = "";

        startButton.interactable = false;
        clickButton.interactable = true;

        StartCoroutine(GameRoutine());
    }

    IEnumerator GameRoutine()
    {
        while (timeLeft > 0)
        {
            timeLeft -= Time.deltaTime;

            timerText.text =
                Mathf.CeilToInt(timeLeft).ToString();

            yield return null;
        }

        EndGame();
    }

    public void Click()
    {
        if (!gameRunning)
            return;

        clicks++;

        scoreText.text = clicks.ToString();
    }

    void EndGame()
    {
        gameRunning = false;

        clickButton.interactable = false;
        startButton.interactable = true;

        GiveReward();
    }

    void GiveReward()
    {
        CurrencyManager cm =
            CurrencyManager.Instance;

        double reward =
            clicks *
            cm.greenPerClick *
            cm.activeMultiplier *
            500;

        cm.greenCoins += reward;

        resultText.text =
            "Clicks: " + clicks +
            "\n+" +
            NumberFormatter.Format(reward) +
            " Green Coins";
    }
}