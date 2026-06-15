using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class FusionManager : MonoBehaviour
{
    public TMP_Text fusionText;
    //public TMP_Text costText;
    public TMP_Text resultText;

    public GameObject fusionPanel;

    [Header("Fusion Recipes")]
    public List<FusionRecipe> recipes = new List<FusionRecipe>();

    void Update()
    {
        CurrencyManager cm =
            CurrencyManager.Instance;

        fusionText.text =
            " " + cm.fusionShards;
    }

    public void Fuse(int index)
    {
        CurrencyManager cm =
            CurrencyManager.Instance;

        if (index < 0 || index >= recipes.Count)
            return;

        FusionRecipe r = recipes[index];

        if (cm.yellowCoins < r.costYellow)
        {
            resultText.text = "Not enough Yellow!";
            return;
        }

        if (cm.greenCoins < r.costGreen)
        {
            resultText.text = "Not enough Green!";
            return;
        }

        if (cm.blueCoins < r.costBlue)
        {
            resultText.text = "Not enough Blue!";
            return;
        }

        cm.yellowCoins -= r.costYellow;
        cm.greenCoins -= r.costGreen;
        cm.blueCoins -= r.costBlue;

        cm.fusionShards += r.fusionReward;

        cm.SaveFusionShards();

        resultText.text =
            "+" + r.fusionReward + " Fusion Shard(s)!";
    }

    public void Open()
    {
        fusionPanel.SetActive(true);
    }

    public void Close()
    {
        fusionPanel.SetActive(false);
    }
}