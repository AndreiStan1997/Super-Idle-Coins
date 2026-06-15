using UnityEngine;
using TMPro;
using System.Collections;

public class GemShopItem : MonoBehaviour
{
    [Header("Settings")]
    public double gemCost = 5;

    public double multiplier = 2;

    public float duration = 30f;

    [Header("UI")]
    public TMP_Text costText;
    public TMP_Text infoText;

    //bool active = false;

    void Start()
    {
        UpdateUI();
    }

    void UpdateUI()
    {
        costText.text = NumberFormatter.Format(gemCost) + " Gems";

        infoText.text =
            "X" + multiplier +
            " Income\n" +
            duration + "s";
    }

    public void Buy()
{
    CurrencyManager cm = CurrencyManager.Instance;

    if (cm.gems < gemCost)
        return;

    cm.gems -= gemCost;

    PlayerPrefs.SetFloat("GEMS", (float)cm.gems);
    PlayerPrefs.Save();

    cm.ActivateBoost(multiplier, duration);
}

    //IEnumerator TemporaryBoost()
//{
  //  CurrencyManager cm = CurrencyManager.Instance;
//
  //  cm.incomeMultiplier = multiplier;
//
  //  yield return new WaitForSeconds(duration);
//
  //  cm.incomeMultiplier = 1;
//
  //  cm.activeBoostCoroutine = null;
//}
}