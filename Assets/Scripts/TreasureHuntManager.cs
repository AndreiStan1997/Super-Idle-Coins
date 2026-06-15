using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class TreasureHuntManager : MonoBehaviour
{
    public Button treasureButton;
    public TMP_Text rewardText;

    RectTransform rt;

    bool active;

    void Start()
    {
        rt = treasureButton.GetComponent<RectTransform>();

        treasureButton.gameObject.SetActive(false);

        StartCoroutine(HuntLoop());
    }

    IEnumerator HuntLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(
                Random.Range(180f, 360f)
            );

            SpawnTreasure();
        }
    }

    void SpawnTreasure()
    {
        active = true;

        treasureButton.gameObject.SetActive(true);

        Vector2[] corners =
{
    new Vector2(-600, 300),   // stânga sus
    new Vector2(600, 300),    // dreapta sus
    new Vector2(-600, -300),  // stânga jos
    new Vector2(600, -300)    // dreapta jos
};

Vector2 selectedCorner =
    corners[Random.Range(0, corners.Length)];

rt.anchoredPosition =
    selectedCorner +
    new Vector2(
        Random.Range(-50, 50),
        Random.Range(-50, 50)
    );

        rewardText.text =
            " Treasure Hunt!";
        
        StartCoroutine(ExpireRoutine());
    }

    IEnumerator ExpireRoutine()
    {
        yield return new WaitForSeconds(30f);

        if (active)
        {
            active = false;

            treasureButton.gameObject.SetActive(false);

            rewardText.text =
                "Treasure Hunt expired!";
        }
    }

    public void FindTreasure()
    {
        if (!active)
            return;

        active = false;

        treasureButton.gameObject.SetActive(false);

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

                rewardText.text =
                    " +10 Gems";
                break;

            case 1:
                cm.whiteCoins += 3;
                cm.SaveWhiteCoins();

                rewardText.text =
                    " +3 White Coins";
                break;

            case 2:
                cm.redCoins += 3;
                cm.SaveRedCoins();

                rewardText.text =
                    " +3 Red Coins";
                break;

            case 3:
                cm.missionTokens += 10;
                cm.SaveMissionTokens();

                rewardText.text =
                    " +10 Tokens";
                break;
        }
    }
}