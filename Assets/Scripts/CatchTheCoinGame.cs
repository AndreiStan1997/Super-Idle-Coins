using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class CatchTheCoinGame : MonoBehaviour
{
    public GameObject coinPrefab;
    public RectTransform spawnArea;

    public TMP_Text timerText;
    public TMP_Text scoreText;
    public TMP_Text endText;

    public Button startButton;

    bool gameRunning;
    int score;

    float timeLeft = 20f;

    Coroutine spawnRoutine;
    Coroutine timerRoutine;

    public void StartGame()
    {
        if (gameRunning)
            return;

        gameRunning = true;
        score = 0;
        timeLeft = 20f;

        endText.text = "";
        scoreText.text = "0";

        spawnRoutine = StartCoroutine(SpawnCoins());
        timerRoutine = StartCoroutine(Timer());
    }

    IEnumerator Timer()
    {
        while (timeLeft > 0)
        {
            timeLeft -= Time.deltaTime;
            timerText.text = Mathf.CeilToInt(timeLeft) + "s";

            yield return null;
        }

        EndGame();
    }

    IEnumerator SpawnCoins()
    {
        while (gameRunning)
        {
            SpawnCoin();

            yield return new WaitForSeconds(Random.Range(0.3f, 0.8f));
        }
    }

    void SpawnCoin()
{
    if (coinPrefab == null || spawnArea == null)
    {
        Debug.LogError("Missing references!");
        return;
    }

    GameObject coin = Instantiate(coinPrefab, spawnArea);

    RectTransform rt = coin.GetComponent<RectTransform>();
    if (rt == null)
    {
        Debug.LogError("Coin prefab missing RectTransform!");
        return;
    }

    Button btn = coin.GetComponent<Button>();
    if (btn == null)
    {
        Debug.LogError("Coin prefab missing Button!");
        return;
    }

    rt.anchoredPosition = new Vector2(
        Random.Range(-spawnArea.rect.width / 2, spawnArea.rect.width / 2),
        Random.Range(-spawnArea.rect.height / 2, spawnArea.rect.height / 2)
    );

    btn.onClick.RemoveAllListeners();
    btn.onClick.AddListener(() =>
    {
        CollectCoin(coin);
    });

    Destroy(coin, 1.5f);
}

    void CollectCoin(GameObject coin)
    {
        if (!gameRunning)
            return;

        score++;
        scoreText.text = score.ToString();

        Destroy(coin);
    }

    void EndGame()
    {
        gameRunning = false;

        if (spawnRoutine != null)
            StopCoroutine(spawnRoutine);

        CurrencyManager cm = CurrencyManager.Instance;

        double reward =
            score *
            cm.greenPerClick *
            cm.activeMultiplier *
            1000;

        cm.greenCoins += reward;

        endText.text =
            "Time's up!\n+" +
            NumberFormatter.Format(reward) +
            " Green Coins";

        startButton.interactable = true;
    }
}