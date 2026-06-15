using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;

public class MemoryGame : MonoBehaviour
{
    public TMP_Text infoText;
    public TMP_Text resultText;

    public Button startButton;

    public Button redButton;
    public Button greenButton;
    public Button blueButton;
    public Button yellowButton;

    public GameObject panel;

public void Open()
{
    panel.SetActive(true);
}

public void Close()
{
    panel.SetActive(false);
}

    List<int> sequence = new List<int>();
    int playerIndex;

    bool inputEnabled;

    void Start()
    {
        DisableButtons();
        resultText.text = "";
    }

    public void StartGame()
    {
        startButton.interactable = false;
        resultText.text = "";

        sequence.Clear();
        StartCoroutine(NextRound());
    }

    IEnumerator NextRound()
    {
        inputEnabled = false;

        playerIndex = 0;

        sequence.Add(Random.Range(0, 4));

        infoText.text = "Watch...";

        DisableButtons();

        yield return new WaitForSeconds(1f);

        yield return StartCoroutine(PlaySequence());

        infoText.text = "Your turn!";
        EnableButtons();

        inputEnabled = true;
    }

    IEnumerator PlaySequence()
    {
        foreach (int id in sequence)
        {
            ShowColor(id);
            yield return new WaitForSeconds(0.6f);
            ClearColor();
            yield return new WaitForSeconds(0.2f);
        }
    }

    void ShowColor(int id)
    {
        GetButton(id).image.color = Color.white;
    }

    void ClearColor()
    {
        redButton.image.color = Color.gray;
        greenButton.image.color = Color.gray;
        blueButton.image.color = Color.gray;
        yellowButton.image.color = Color.gray;
    }

    Button GetButton(int id)
    {
        return id switch
        {
            0 => redButton,
            1 => greenButton,
            2 => blueButton,
            3 => yellowButton,
            _ => redButton
        };
    }

    public void PressButton(int id)
    {
        if (!inputEnabled)
            return;

        if (sequence[playerIndex] == id)
        {
            playerIndex++;

            if (playerIndex >= sequence.Count)
            {
                StartCoroutine(NextRound());
            }
        }
        else
        {
            GameOver();
        }
    }

    void GameOver()
    {
        inputEnabled = false;

        infoText.text = "Game Over";

        int score = sequence.Count - 1;

        GiveReward(score);

        startButton.interactable = true;
    }

    void GiveReward(int score)
    {
        CurrencyManager cm = CurrencyManager.Instance;

        double reward =
            score *
            cm.greenPerClick *
            cm.activeMultiplier *
            2000;

        cm.greenCoins += reward;

        resultText.text =
            "Score: " + score + "\n+" +
            NumberFormatter.Format(reward) +
            " Green Coins";
    }

    void EnableButtons()
    {
        redButton.interactable = true;
        greenButton.interactable = true;
        blueButton.interactable = true;
        yellowButton.interactable = true;
    }

    void DisableButtons()
    {
        redButton.interactable = false;
        greenButton.interactable = false;
        blueButton.interactable = false;
        yellowButton.interactable = false;
    }
}