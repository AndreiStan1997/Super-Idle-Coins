using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class FallingStarManager : MonoBehaviour
{
    public Button starButton;
    public TMP_Text rewardText;

    RectTransform rt;

    bool active;

    void Start()
    {
        rt = starButton.GetComponent<RectTransform>();

        starButton.gameObject.SetActive(false);

        StartCoroutine(StarLoop());
    }

    IEnumerator StarLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(
                Random.Range(45f, 120f)
            );

            SpawnStar();
        }
    }

    void SpawnStar()
    {
        active = true;

        starButton.gameObject.SetActive(true);

        rt.anchoredPosition =
            new Vector2(
                Random.Range(-500, 500),
                350
            );
    }

    void Update()
    {
        if (!active)
            return;

        rt.anchoredPosition +=
            Vector2.down * 250f * Time.deltaTime;

        if (rt.anchoredPosition.y < -350)
        {
            active = false;

            starButton.gameObject.SetActive(false);

            rewardText.text =
                " Star faded away";
        }
    }

    public void CatchStar()
    {
        if (!active)
            return;

        active = false;

        starButton.gameObject.SetActive(false);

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
                cm.gems += 2;
                PlayerPrefs.SetFloat("GEMS", (float)cm.gems);
    PlayerPrefs.Save();

                rewardText.text =
                    " +2 Gems";
                break;

            case 1:
                cm.whiteCoins += 1;
                cm.SaveWhiteCoins();

                rewardText.text =
                    " +1 White Coin";
                break;

            case 2:
                cm.redCoins += 1;
                cm.SaveRedCoins();

                rewardText.text =
                    " +1 Red Coin";
                break;

            case 3:
                cm.missionTokens += 3;
                cm.SaveMissionTokens();

                rewardText.text =
                    " +3 Mission Tokens";
                break;
        }
    }
}