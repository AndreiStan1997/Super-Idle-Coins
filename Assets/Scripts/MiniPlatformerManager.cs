using UnityEngine;
using TMPro;

public class MiniPlatformerManager : MonoBehaviour
{
    public static MiniPlatformerManager Instance;

    void Awake()
    {
        Instance = this;
    }

    public GameObject panel;

    public TMP_Text yellowText;
    public TMP_Text greenText;
    public TMP_Text blueText;

    int yellow;
    int green;
    int blue;

    public RectTransform player;
Vector2 startPos;
public Transform coinsParent;

    public void Open()
{
    panel.SetActive(true);

    yellow = 0;
    green = 0;
    blue = 0;

    Refresh();

    // save start position
    startPos = player.anchoredPosition;
}

    public void Close()
    {
        ClaimRewards();
        panel.SetActive(false);
    }

    public void CollectCoin(TileType type)
    {
        switch (type)
        {
            case TileType.Yellow:
                yellow++;
                break;

            case TileType.Green:
                green++;
                break;

            case TileType.Blue:
                blue++;
                break;
        }

        Refresh();
    }

    void Refresh()
    {
        yellowText.text = yellow.ToString();
        greenText.text = green.ToString();
        blueText.text = blue.ToString();
    }

    void ClaimRewards()
    {
        CurrencyManager cm = CurrencyManager.Instance;

        cm.yellowCoins += yellow * cm.yellowPerMove;
        cm.greenCoins += green * cm.greenPerClick;
        cm.blueCoins += blue * cm.bluePerSecond;
    }

    public void ResetLevel()
{
    // reset player
    player.anchoredPosition = startPos;

    var p = player.GetComponent<UIPlatformerPlayer>();
    if (p != null)
        p.ResetState();

    // reset coins
    foreach (Transform c in coinsParent)
        c.gameObject.SetActive(true);

    yellow = 0;
    green = 0;
    blue = 0;

    Refresh();
}
}