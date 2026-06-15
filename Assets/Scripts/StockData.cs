using System;

[Serializable]
public class StockData
{
    public string stockName;

    public double currentPrice = 10;

    public float minChange = -0.1f;

    public float maxChange = 0.1f;

    public int ownedShares;
}