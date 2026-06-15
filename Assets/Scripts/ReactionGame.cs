using UnityEngine;
using TMPro;
using System.Collections;

public class ReactionGame : MonoBehaviour
{
    public TMP_Text statusText;
    public TMP_Text resultText;
    public TMP_Text bestText;

    public UnityEngine.UI.Button startButton;

    bool gameRunning;
    bool waitingForClick;

    float startTime;

    const string BEST_KEY = "BEST_REACTION";

    void Start()
    {
        resultText.text = "";

        float best = PlayerPrefs.GetFloat(BEST_KEY, 0);
        bestText.text = best > 0
            ? "Best: " + Mathf.RoundToInt(best) + " ms"
            : "Best: ---";
    }

    void Update()
    {
        if (waitingForClick && Input.GetMouseButtonDown(0))
        {
            ClickNow();
        }
    }

    public void StartGame()
    {
        if (gameRunning)
            return;

        gameRunning = true;
        waitingForClick = false;

        resultText.text = "";
        statusText.text = "Wait...";

        StartCoroutine(GameRoutine());
    }

    IEnumerator GameRoutine()
    {
        startButton.interactable = false;

        float wait = Random.Range(1f, 5f);

        yield return new WaitForSecondsRealtime(wait);

        statusText.text = "CLICK NOW!";

        waitingForClick = true;

        startTime = Time.realtimeSinceStartup;
    }

    void ClickNow()
    {
        if (!waitingForClick)
            return;

        waitingForClick = false;

        float reactionTime =
            (Time.realtimeSinceStartup - startTime) * 1000f;

        GiveReward(reactionTime);

        SaveBest(reactionTime);

        statusText.text = "Finished";

        startButton.interactable = true;
        gameRunning = false;
    }

    void GiveReward(float ms)
    {
        CurrencyManager cm = CurrencyManager.Instance;

        if (ms < 200)
        {
            cm.gems += 10;

            resultText.text =
                "Amazing!\n" +
                Mathf.RoundToInt(ms) +
                " ms\n+10 Gems";
        }
        else if (ms < 300)
        {
            cm.gems += 5;

            resultText.text =
                "Great!\n" +
                Mathf.RoundToInt(ms) +
                " ms\n+5 Gems";
        }
        else if (ms < 500)
        {
            double reward =
                cm.greenPerClick *
                cm.activeMultiplier *
                1000;

            cm.greenCoins += reward;

            resultText.text =
                Mathf.RoundToInt(ms) +
                " ms\n+" +
                NumberFormatter.Format(reward) +
                " Green Coins";
        }
        else
        {
            double reward =
                cm.greenPerClick *
                cm.activeMultiplier *
                500;

            cm.greenCoins += reward;

            resultText.text =
                Mathf.RoundToInt(ms) +
                " ms\n+" +
                NumberFormatter.Format(reward) +
                " Green Coins";
        }
    }

    void SaveBest(float ms)
    {
        float best = PlayerPrefs.GetFloat(BEST_KEY, 999999);

        if (ms < best)
        {
            PlayerPrefs.SetFloat(BEST_KEY, ms);
            PlayerPrefs.Save();

            bestText.text =
                "Best: " + Mathf.RoundToInt(ms) + " ms";
        }
    }

    public void ResetBest()
{
    PlayerPrefs.DeleteKey(BEST_KEY);
    PlayerPrefs.Save();

    bestText.text = "Best: ---";
}
}