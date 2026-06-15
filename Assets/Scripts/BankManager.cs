using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class BankManager : MonoBehaviour
{
    [Header("Deposits")]
    public double yellowDeposit;
    public double greenDeposit;
    public double blueDeposit;

    [Header("Interest")]
    public float interestInterval = 60f; // 60 sec
    public float interestRate = 0.01f;    // 1%

    [Header("UI")]
    public TMP_Text yellowText;
    public TMP_Text greenText;
    public TMP_Text blueText;

    public GameObject bankPanel;
    public TMP_InputField depositInput;

    void Start()
    {
        InvokeRepeating(
            nameof(ApplyInterest),
            interestInterval,
            interestInterval
        );
    }

    void ApplyInterest()
    {
        yellowDeposit += yellowDeposit * interestRate;
        greenDeposit += greenDeposit * interestRate;
        blueDeposit += blueDeposit * interestRate;
    }

        public void DepositYellow()
{
    double amount;

    if (!double.TryParse(depositInput.text, out amount))
        return;

    CurrencyManager cm =
        CurrencyManager.Instance;

    if (cm.yellowCoins < amount)
        return;

    cm.yellowCoins -= amount;
    yellowDeposit += amount;

    //cm.SaveEnergy();
}

    public void DepositGreen()
{
    double amount;

    if (!double.TryParse(depositInput.text, out amount))
        return;

    CurrencyManager cm =
        CurrencyManager.Instance;

    if (cm.greenCoins < amount)
        return;

    cm.greenCoins -= amount;
    greenDeposit += amount;
}

    public void DepositBlue()
{
    double amount;

    if (!double.TryParse(depositInput.text, out amount))
        return;

    CurrencyManager cm =
        CurrencyManager.Instance;

    if (cm.blueCoins < amount)
        return;

    cm.blueCoins -= amount;
    blueDeposit += amount;
}

        public void WithdrawYellow()
    {
        CurrencyManager.Instance.yellowCoins += yellowDeposit;
        yellowDeposit = 0;
    }

    public void WithdrawGreen()
    {
        CurrencyManager.Instance.greenCoins += greenDeposit;
        greenDeposit = 0;
    }

    public void WithdrawBlue()
    {
        CurrencyManager.Instance.blueCoins += blueDeposit;
        blueDeposit = 0;
    }

        void Update()
    {
        yellowText.text =
            "Yellow: " + NumberFormatter.Format(yellowDeposit);

        greenText.text =
            "Green: " + NumberFormatter.Format(greenDeposit);

        blueText.text =
            "Blue: " + NumberFormatter.Format(blueDeposit);
    }
    
        public void Open()
    {
        bankPanel.SetActive(true);
    }

    public void Close()
    {
        bankPanel.SetActive(false);
    }
}
