using System;

[Serializable]
public class BankDepositData
{
    public string name;

    public double amount;

    public float interestRate = 0.01f; // 1%
}