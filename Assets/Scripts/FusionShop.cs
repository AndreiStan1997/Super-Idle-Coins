using UnityEngine;
using TMPro;

public class FusionShop : MonoBehaviour
{
    public TMP_Text fusionText;
    public TMP_Text resultText;

    void Update()
    {
        fusionText.text =
            " " +
            CurrencyManager.Instance.fusionShards;
    }

    public void BuyGems()
    {
        CurrencyManager cm =
            CurrencyManager.Instance;

        if (cm.fusionShards < 1)
        {
            resultText.text =
                "Not enough Fusion!";
            return;
        }

        cm.fusionShards -= 1;
        cm.gems += 25;

        cm.SaveFusionShards();
        PlayerPrefs.SetFloat("GEMS", (float)cm.gems);
    PlayerPrefs.Save();

        resultText.text =
            "+25 Gems";
    }

    public void BuyTokens()
    {
        CurrencyManager cm =
            CurrencyManager.Instance;

        if (cm.fusionShards < 2)
        {
            resultText.text =
                "Not enough Fusion!";
            return;
        }

        cm.fusionShards -= 2;
        cm.missionTokens += 50;

        cm.SaveFusionShards();
        cm.SaveMissionTokens();

        resultText.text =
            "+50 Tokens";
    }

    public void BuyWhiteCoin()
    {
        CurrencyManager cm =
            CurrencyManager.Instance;

        if (cm.fusionShards < 5)
        {
            resultText.text =
                "Not enough Fusion!";
            return;
        }

        cm.fusionShards -= 5;
        cm.whiteCoins += 1;

        cm.SaveFusionShards();
        cm.SaveWhiteCoins();

        resultText.text =
            "+1 White Coin";
    }

    public void BuyRedCoin()
    {
        CurrencyManager cm =
            CurrencyManager.Instance;

        if (cm.fusionShards < 10)
        {
            resultText.text =
                "Not enough Fusion!";
            return;
        }

        cm.fusionShards -= 10;
        cm.redCoins += 1;

        cm.SaveFusionShards();
        cm.SaveRedCoins();

        resultText.text =
            "+1 Red Coin";
    }
    public GameObject fusionShopPanel;

public void Open()
{
    fusionShopPanel.SetActive(true);
}

public void Close()
{
    fusionShopPanel.SetActive(false);
}
}