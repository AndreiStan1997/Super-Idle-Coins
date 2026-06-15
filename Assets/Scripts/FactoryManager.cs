using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;

public class FactoryManager : MonoBehaviour
{
    public static FactoryManager Instance;

    [Header("Products")]
    public List<FactoryProductData> products =
        new List<FactoryProductData>();

    [Header("UI")]
    public TMP_Text productNameText;
    public TMP_Text timerText;
    public TMP_Text resultText;

    public Button claimButton;

    [Header("Panel")]
    public GameObject factoryPanel;

    bool producing;
    bool finished;

    float timer;

    FactoryProductData currentProduct;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (claimButton != null)
            claimButton.interactable = false;

        timerText.text = "";
        productNameText.text = "";
    }

    void Update()
    {
        if (!producing)
            return;

        timer -= Time.deltaTime;

        timerText.text =
            Mathf.CeilToInt(timer) + "s";

        if (timer <= 0)
        {
            FinishProduction();
        }
    }

    public void StartProduction(int index)
    {
        if (producing)
        {
            resultText.text =
                "Factory is already busy!";
            return;
        }

        if (index < 0 ||
            index >= products.Count)
        {
            return;
        }

        FactoryProductData product =
            products[index];

        CurrencyManager cm =
            CurrencyManager.Instance;

        if (cm.fusionShards <
            product.fusionCost)
        {
            resultText.text =
                "Not enough Fusion Shards!";
            return;
        }

        cm.fusionShards -=
            product.fusionCost;

        cm.SaveFusionShards();

        currentProduct = product;

        producing = true;
        finished = false;

        timer =
            product.productionTime;

        productNameText.text =
            product.productName;

        resultText.text =
            "Production Started!";
    }

    void FinishProduction()
    {
        producing = false;
        finished = true;

        timerText.text =
            "COMPLETE";

        if (claimButton != null)
            claimButton.interactable = true;

        resultText.text =
            "Product Ready!";
    }

    public void Claim()
    {
        if (!finished)
            return;

        CurrencyManager cm =
            CurrencyManager.Instance;

        cm.dollars +=
            currentProduct.dollarReward;

        cm.SaveDollars();

        resultText.text =
            "+$" +
            NumberFormatter.Format(
                currentProduct.dollarReward
            );

        finished = false;

        if (claimButton != null)
            claimButton.interactable = false;

        productNameText.text = "";
        timerText.text = "";
    }

    public void Open()
    {
        factoryPanel.SetActive(true);
    }

    public void Close()
    {
        factoryPanel.SetActive(false);
    }
}