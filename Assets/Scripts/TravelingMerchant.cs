using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class TravelingMerchant : MonoBehaviour
{
    public GameObject panel;

    public TMP_Text offerText;
    public TMP_Text timerText;

    public Button buyButton;

    bool merchantActive;

    int offerId;

    void Start()
    {
        panel.SetActive(false);

        StartCoroutine(MerchantLoop());
    }

    IEnumerator MerchantLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(
                Random.Range(300f, 900f)
            );

            SpawnMerchant();
        }
    }

    void SpawnMerchant()
    {
        merchantActive = true;

        panel.SetActive(true);

        GenerateOffer();

        StartCoroutine(MerchantTimer());
    }

    IEnumerator MerchantTimer()
    {
        float timeLeft = 300f;

        while (timeLeft > 0 && merchantActive)
        {
            timerText.text =
                "Leaves in: " +
                Mathf.CeilToInt(timeLeft) +
                "s";

            timeLeft -= 1f;

            yield return new WaitForSeconds(1f);
        }

        if (merchantActive)
        {
            CloseMerchant();
        }
    }

    void GenerateOffer()
    {
        offerId = Random.Range(0, 5);

        switch (offerId)
        {
            case 0:
                offerText.text =
                    " 5 Gems\nCost:  25 Red Coins";
                break;

            case 1:
                offerText.text =
                    " 2 White Coins\nCost:  10 Gems";
                break;

            case 2:
                offerText.text =
                    " 10 Mission Tokens\nCost:  1 White Coin";
                break;

            case 3:
                offerText.text =
                    " 20 Red Coins\nCost:  1 White Coin";
                break;

            case 4:
                offerText.text =
                    " 25 Gems\nCost:  50 Red Coins";
                break;
        }
    }

    public void Buy()
    {
        CurrencyManager cm =
            CurrencyManager.Instance;

        switch (offerId)
        {
            case 0:
                if (cm.redCoins < 25)
                    return;

                cm.redCoins -= 25;
                cm.SaveRedCoins();

                cm.gems += 5;
                PlayerPrefs.SetFloat("GEMS", (float)cm.gems);
    PlayerPrefs.Save();
                break;

            case 1:
                if (cm.gems < 10)
                    return;

                cm.gems -= 10;
                PlayerPrefs.SetFloat("GEMS", (float)cm.gems);
    PlayerPrefs.Save();

                cm.whiteCoins += 2;
                cm.SaveWhiteCoins();
                break;

            case 2:
                if (cm.whiteCoins < 1)
                    return;

                cm.whiteCoins -= 1;
                cm.SaveWhiteCoins();

                cm.missionTokens += 10;
                cm.SaveMissionTokens();
                break;

            case 3:
                if (cm.whiteCoins < 1)
                    return;

                cm.whiteCoins -= 1;
                cm.SaveWhiteCoins();

                cm.redCoins += 20;
                cm.SaveRedCoins();
                break;

            case 4:
                if (cm.redCoins < 50)
                    return;

                cm.redCoins -= 50;
                cm.SaveRedCoins();

                cm.gems += 25;
                PlayerPrefs.SetFloat("GEMS", (float)cm.gems);
    PlayerPrefs.Save();
                break;
        }

        offerText.text =
            " Purchase Complete";

        buyButton.interactable = false;
    }

    public void CloseMerchant()
    {
        merchantActive = false;

        panel.SetActive(false);

        buyButton.interactable = true;
    }
}