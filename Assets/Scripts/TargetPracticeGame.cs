using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class TargetPracticeGame : MonoBehaviour
{
    public GameObject targetPrefab;
    public RectTransform spawnArea;

    public TMP_Text timerText;
    public TMP_Text scoreText;
    public TMP_Text resultText;

    public Button startButton;

    bool gameRunning;

    int score;
    float timeLeft;

    Coroutine spawnRoutine;

    public void StartGame()
    {
        if (gameRunning)
            return;

        gameRunning = true;

        score = 0;
        timeLeft = 20f;

        scoreText.text = "0";
        resultText.text = "";

        startButton.interactable = false;

        spawnRoutine = StartCoroutine(SpawnTargets());
        StartCoroutine(GameTimer());
    }

    IEnumerator GameTimer()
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

    IEnumerator SpawnTargets()
    {
        while (gameRunning)
        {
            SpawnTarget();

            yield return new WaitForSeconds(0.5f);
        }
    }

    void SpawnTarget()
    {
        GameObject target =
            Instantiate(targetPrefab, spawnArea);

        RectTransform rt =
            target.GetComponent<RectTransform>();

        rt.anchoredPosition = new Vector2(
            Random.Range(
                -spawnArea.rect.width / 2,
                spawnArea.rect.width / 2),
            Random.Range(
                -spawnArea.rect.height / 2,
                spawnArea.rect.height / 2)
        );

        Button btn = target.GetComponent<Button>();

        btn.onClick.AddListener(() =>
        {
            HitTarget(target);
        });

        Destroy(target, 2f);
    }

    void HitTarget(GameObject target)
    {
        if (!gameRunning)
            return;

        score++;

        scoreText.text = score.ToString();

        Destroy(target);
    }

    void EndGame()
    {
        gameRunning = false;

        if (spawnRoutine != null)
            StopCoroutine(spawnRoutine);

        startButton.interactable = true;

        GiveReward();
    }

    void GiveReward()
    {
        CurrencyManager cm =
            CurrencyManager.Instance;

        double reward =
            score *
            cm.greenPerClick *
            cm.activeMultiplier *
            1000;

        cm.greenCoins += reward;

        resultText.text =
            "Score: " + score +
            "\n+" +
            NumberFormatter.Format(reward) +
            " Green Coins";
    }
}