using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class StockMarketManager : MonoBehaviour
{
    public TMP_Text stockNameText;
public TMP_Text priceText;
public TMP_Text ownedText;
public GameObject stockPanel;
int selectedStock = 0;
    public List<StockData> stocks =
        new List<StockData>();

    void Start()
    {
        InvokeRepeating(
            nameof(UpdatePrices),
            60f,
            60f
        );
    }

    void Update()
{
    RefreshUI();
}

    void UpdatePrices()
    {
        foreach (StockData stock in stocks)
        {
            float change =
                Random.Range(
                    stock.minChange,
                    stock.maxChange
                );

            stock.currentPrice *=
                (1 + change);

            if (stock.currentPrice < 1)
                stock.currentPrice = 1;
        }
    }

    void RefreshUI()
{
    StockData stock =
        stocks[selectedStock];

    stockNameText.text =
        stock.stockName;

    priceText.text =
        "Price: " +
        NumberFormatter.Format(
            stock.currentPrice
        );

    ownedText.text =
        "Owned: " +
        stock.ownedShares;
}

    public void BuyShare()
{
    StockData stock =
        stocks[selectedStock];

    CurrencyManager cm =
        CurrencyManager.Instance;

    if (cm.redCoins <
        stock.currentPrice)
        return;

    cm.redCoins -=
        stock.currentPrice;

    stock.ownedShares++;

    cm.SaveRedCoins();
}

    public void SellShare()
{
    StockData stock =
        stocks[selectedStock];

    if (stock.ownedShares <= 0)
        return;

    CurrencyManager cm =
        CurrencyManager.Instance;

    stock.ownedShares--;

    cm.redCoins +=
        stock.currentPrice;

    cm.SaveRedCoins();
}

    public void NextStock()
{
    selectedStock++;

    if (selectedStock >=
        stocks.Count)
    {
        selectedStock = 0;
    }
}

    public void PreviousStock()
{
    selectedStock--;

    if (selectedStock < 0)
    {
        selectedStock =
            stocks.Count - 1;
    }
}
public void Open()
{
    stockPanel.SetActive(true);
}
public void Close()
{
    stockPanel.SetActive(false);
}

}