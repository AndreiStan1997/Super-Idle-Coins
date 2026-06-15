using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public TMP_Text yellowText;
    public TMP_Text greenText;
    public TMP_Text blueText;
    public TMP_Text fusionText;
    public TMP_Text energyText;
    public TMP_Text dollarsText;
    public TMP_Text diceText;

    public TMP_Text objectiveText;
    public TMP_Text gemsText;
    public TMP_Text whiteText;
    public TMP_Text redText;

    [Header("Income Texts")]
public TMP_Text yellowIncomeText;
public TMP_Text greenIncomeText;
public TMP_Text blueIncomeText;
public TMP_Text missionTokenText;

//public TMP_Text stockNameText;
//public TMP_Text priceText;
//public TMP_Text ownedText;
//int selectedStock = 0;

//RandomEventManager rem =
  //  RandomEventManager.Instance;
    

    LevelManager levelManager;

    void Start()
    {
        levelManager = FindAnyObjectByType<LevelManager>();
    }

    void Update()
{
    CurrencyManager cm = CurrencyManager.Instance;
    RandomEventManager rem = RandomEventManager.Instance;

    double yellowEvent = 1;
    double greenEvent = 1;
    double blueEvent = 1;

    if (rem != null)
    {
        yellowEvent = rem.yellowMultiplier;
        greenEvent = rem.greenMultiplier;
        blueEvent = rem.blueMultiplier;
    }

    fusionText.text =
    "" +
    CurrencyManager.Instance.fusionShards;

    energyText.text =
            " " +
            CurrencyManager.Instance.energy +
            "/" +
            CurrencyManager.maxEnergy;

    diceText.text =
    " " +
    CurrencyManager.Instance.dice +
    "/" +
    CurrencyManager.maxDice;

    redText.text =
        NumberFormatter.Format(cm.redCoins);

    whiteText.text =
        NumberFormatter.Format(cm.whiteCoins);

    yellowText.text =
        NumberFormatter.Format(cm.yellowCoins);

    greenText.text =
        NumberFormatter.Format(cm.greenCoins);

    blueText.text =
        NumberFormatter.Format(cm.blueCoins);

    gemsText.text =
        NumberFormatter.Format(cm.gems);

    yellowIncomeText.text =
        NumberFormatter.Format(
            cm.yellowPerMove *
            cm.activeMultiplier *
            yellowEvent
        ) + "/move";

    greenIncomeText.text =
        NumberFormatter.Format(
            cm.greenPerClick *
            cm.activeMultiplier *
            greenEvent
        ) + "/click";

    double idleMultiplier =
        cm.idleBonusActive ? cm.idleBlueMultiplier : 1;

    blueIncomeText.text =
        NumberFormatter.Format(
            cm.bluePerSecond *
            cm.activeMultiplier *
            idleMultiplier *
            blueEvent
        ) + "/sec";

    objectiveText.text =
        levelManager.GetCurrentObjective();

    missionTokenText.text =
        NumberFormatter.Format(cm.missionTokens);

    dollarsText.text =
    "$ " +
    NumberFormatter.Format(
        CurrencyManager.Instance.dollars
    );
}
}