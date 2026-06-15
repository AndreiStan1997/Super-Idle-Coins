using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class TreasureGoblin : MonoBehaviour
{
    public Button goblinButton;
    public TMP_Text infoText;

    void Start()
    {
        goblinButton.gameObject.SetActive(false);

        StartCoroutine(GoblinLoop());
    }

    IEnumerator GoblinLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(
                Random.Range(120f, 300f)
            );

            SpawnGoblin();
        }
    }

    void SpawnGoblin()
    {
        goblinButton.gameObject.SetActive(true);

        RectTransform rt =
            goblinButton.GetComponent<RectTransform>();

        rt.anchoredPosition =
            new Vector2(
                Random.Range(-400, 400),
                Random.Range(-200, 200)
            );

        StartCoroutine(EscapeRoutine());
    }

    IEnumerator EscapeRoutine()
    {
        yield return new WaitForSeconds(5f);

        if (goblinButton.gameObject.activeSelf)
        {
            goblinButton.gameObject.SetActive(false);

            infoText.text =
                " Treasure Goblin escaped!";
        }
    }

    public void CatchGoblin()
    {
        goblinButton.gameObject.SetActive(false);

        GiveReward();
    }

    void GiveReward()
    {
        CurrencyManager cm =
            CurrencyManager.Instance;

        int reward =
            Random.Range(0, 4);

        switch (reward)
        {
            case 0:
                cm.gems += 10;
                PlayerPrefs.SetFloat("GEMS", (float)cm.gems);
    PlayerPrefs.Save();

                infoText.text =
                    " +10 Gems";
                break;

            case 1:
                cm.redCoins += 5;
                cm.SaveRedCoins();

                infoText.text =
                    " +5 Red Coins";
                break;

            case 2:
                cm.whiteCoins += 5;
                cm.SaveWhiteCoins();

                infoText.text =
                    " +5 White Coins";
                break;

            case 3:
                cm.missionTokens += 10;
                cm.SaveMissionTokens();

                infoText.text =
                    " +10 Mission Tokens";
                break;
        }
    }
}