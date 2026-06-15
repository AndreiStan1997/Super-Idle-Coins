using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class BalloonManager : MonoBehaviour
{
    public Button balloonButton;
    public TMP_Text rewardText;

    RectTransform rt;

    bool active;

    void Start()
    {
        rt = balloonButton.GetComponent<RectTransform>();

        balloonButton.gameObject.SetActive(false);

        StartCoroutine(BalloonLoop());
    }

    IEnumerator BalloonLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(
                Random.Range(60f, 180f)
            );

            SpawnBalloon();
        }
    }

    void SpawnBalloon()
    {
        active = true;

        balloonButton.gameObject.SetActive(true);

        rt.anchoredPosition =
            new Vector2(-600, Random.Range(-250, 250));
    }

    void Update()
    {
        if (!active)
            return;

        rt.anchoredPosition +=
            Vector2.right * 200f * Time.deltaTime;

        if (rt.anchoredPosition.x > 700)
        {
            active = false;

            balloonButton.gameObject.SetActive(false);

            rewardText.text =
                " Balloon escaped!";
        }
    }

    public void PopBalloon()
    {
        if (!active)
            return;

        active = false;

        balloonButton.gameObject.SetActive(false);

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
                    " +3 Tokens";
                break;
        }
    }
}