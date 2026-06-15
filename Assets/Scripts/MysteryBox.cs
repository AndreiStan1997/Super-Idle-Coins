using UnityEngine;
using TMPro;
using System.Collections;

public class MysteryBox : MonoBehaviour
{
    public GameObject panel;
    public TMP_Text rewardText;

    bool opened;

    void Start()
    {
        panel.SetActive(false);

        StartCoroutine(BoxLoop());
    }

    IEnumerator BoxLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(
                Random.Range(180f, 360f)
            );

            ShowBox();
        }
    }

    void ShowBox()
    {
        opened = false;

        rewardText.text = "";

        panel.SetActive(true);
    }

    public void OpenBox()
    {
        if (opened)
            return;

        opened = true;

        GiveReward();

        StartCoroutine(CloseBox());
    }

    IEnumerator CloseBox()
    {
        yield return new WaitForSeconds(2f);

        panel.SetActive(false);
    }

    void GiveReward()
    {
        CurrencyManager cm =
            CurrencyManager.Instance;

        int reward =
            Random.Range(0, 6);

        switch (reward)
        {
            case 0:
                cm.greenCoins +=
                    cm.greenPerClick *
                    cm.activeMultiplier *
                    1000;

                rewardText.text =
                    " Green Coins!";
                break;

            case 1:
                cm.yellowCoins +=
                    cm.yellowPerMove *
                    cm.activeMultiplier *
                    1000;

                rewardText.text =
                    " Yellow Coins!";
                break;

            case 2:
                cm.blueCoins +=
                    cm.bluePerSecond *
                    cm.activeMultiplier *
                    1000;

                rewardText.text =
                    " Blue Coins!";
                break;

            case 3:
                cm.gems += 5;
                PlayerPrefs.SetFloat("GEMS", (float)cm.gems);
    PlayerPrefs.Save();

                rewardText.text =
                    " +5 Gems!";
                break;

            case 4:
                cm.whiteCoins += 1;
                cm.SaveWhiteCoins();

                rewardText.text =
                    " +1 White Coin!";
                break;

            case 5:
                cm.redCoins += 1;
                cm.SaveRedCoins();

                rewardText.text =
                    " +1 Red Coin!";
                break;
        }
    }
}