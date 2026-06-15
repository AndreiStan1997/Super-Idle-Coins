using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class SlotMachine : MonoBehaviour
{
    public GameObject panel;

    [Header("UI Symbols")]
    public Image symbol1;
    public Image symbol2;
    public Image symbol3;

    [Header("Sprites")]
    public Sprite cherry;
    public Sprite star;
    public Sprite diamond;
    public Sprite crown;

    [Header("UI")]
    public TMP_Text resultText;
    public Button spinButton;

    [Header("Config")]
    public int spinCost = 20;
    public float spinAnimationTime = 1.2f;
    public float spinSpeed = 0.05f;

    Sprite[] allSymbols;

    enum Symbol
    {
        Cherry,
        Star,
        Diamond,
        Crown
    }

    void Start()
    {
        allSymbols = new Sprite[]
        {
            cherry,
            star,
            diamond,
            crown
        };

        resultText.text = "";
    }

    public void Spin()
    {
        CurrencyManager cm = CurrencyManager.Instance;

        if (cm.redCoins < spinCost)
        {
            resultText.text = "Not enough Red Coins!";
            return;
        }

        cm.redCoins -= spinCost;
        cm.SaveRedCoins();

        StartCoroutine(SpinRoutine());
    }

    IEnumerator SpinRoutine()
    {
        spinButton.interactable = false;
        resultText.text = "Spinning...";

        Symbol a = Symbol.Cherry;
        Symbol b = Symbol.Cherry;
        Symbol c = Symbol.Cherry;

        float t = 0;

        while (t < spinAnimationTime)
        {
            a = GetRandomSymbol();
            b = GetRandomSymbol();
            c = GetRandomSymbol();

            symbol1.sprite = GetSprite(a);
            symbol2.sprite = GetSprite(b);
            symbol3.sprite = GetSprite(c);

            t += spinSpeed;
            yield return new WaitForSeconds(spinSpeed);
        }

        Evaluate(a, b, c);

        spinButton.interactable = true;
    }

    Symbol GetRandomSymbol()
    {
        return (Symbol)Random.Range(0, 4);
    }

    Sprite GetSprite(Symbol s)
    {
        switch (s)
        {
            case Symbol.Cherry: return cherry;
            case Symbol.Star: return star;
            case Symbol.Diamond: return diamond;
            case Symbol.Crown: return crown;
        }
        return null;
    }

    void Evaluate(Symbol a, Symbol b, Symbol c)
    {
        CurrencyManager cm = CurrencyManager.Instance;

        if (a == b && b == c)
        {
            switch (a)
            {
                case Symbol.Cherry:
                    cm.gems += 50;
                    PlayerPrefs.SetFloat("GEMS", (float)cm.gems);
    PlayerPrefs.Save();
                    resultText.text = "JACKPOT! +50 Gems";
                    break;

                case Symbol.Star:
                    cm.ActivateBoost(3, 60f);
                    resultText.text = "Income x3 for 60s!";
                    break;

                case Symbol.Diamond:
                    cm.redCoins += 200;
                    cm.SaveRedCoins();
                    resultText.text = "MEGA WIN! +200 Red Coins";
                    break;

                case Symbol.Crown:
                    cm.gems += 200;
                    PlayerPrefs.SetFloat("GEMS", (float)cm.gems);
    PlayerPrefs.Save();
                    resultText.text = "ROYAL JACKPOT! +200 Gems";
                    break;
            }

            return;
        }

        if (a == b || b == c || a == c)
        {
            cm.gems += 10;
            PlayerPrefs.SetFloat("GEMS", (float)cm.gems);
    PlayerPrefs.Save();

            resultText.text = "Pair! +10 Gems";
            return;
        }

        resultText.text = "No win...";
    }
    public void Open()
{
    panel.SetActive(true);
}
    public void Close()
{
    panel.SetActive(false);
}
}