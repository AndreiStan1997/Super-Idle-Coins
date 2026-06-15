using UnityEngine;
using System.Collections;

public class CurrencyManager : MonoBehaviour
{
    public static CurrencyManager Instance;

    Coroutine activeBoostCoroutine;

    [Header("Global Multiplier")]
public double activeMultiplier = 1;
public float boostDuration;
public float boostTimeLeft;
public bool boostActive;

public System.Action OnBoostChanged;

    [Header("Currencies")]
    public int energy;
    public const int maxEnergy = 100;
    public int fusionShards;
    public double dollars;
    public int dice;
    public const int maxDice = 5;
    public double yellowCoins;
    public double greenCoins;
    public double blueCoins;
    public double gems;
    const string DOLLARS_KEY = "DOLLARS";
    const string DICE_KEY = "DICE";
    [Header("White Coins")]
public double whiteCoins;
    [Header("Red Coins")]
public double redCoins;
[Header("Mission Tokens")]
public int missionTokens;

    [Header("Income")]
    public double yellowPerMove = 1;
    public double greenPerClick = 1;
    public double bluePerSecond = 1;

    [Header("Critical Clicks")]
public float critChance = 0.02f;

public double critMultiplier = 5;

[Header("Idle Bonus")]
public float idleDelay = 60f;

public double idleBlueMultiplier = 2;

float idleTimer;

public bool idleBonusActive;

    const string GEMS_KEY = "GEMS";
    const string WHITE_KEY = "WHITE_COINS";
    const string RED_KEY = "RED_COINS";
    const string MISSION_TOKEN_KEY = "MISSION_TOKENS";

    Vector3 lastMousePosition;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        dice =
    PlayerPrefs.GetInt(
        DICE_KEY,
        5
    );

        dollars =
    PlayerPrefs.GetFloat(
        DOLLARS_KEY,
        0
    );

        energy =
    PlayerPrefs.GetInt(
        "Energy",
        100
    );

        fusionShards =
    PlayerPrefs.GetInt(
        "FusionShards",
        0
    );
        gems = PlayerPrefs.GetFloat(GEMS_KEY, 0);
        whiteCoins = PlayerPrefs.GetFloat(WHITE_KEY, 0);
        redCoins = PlayerPrefs.GetFloat(RED_KEY, 0);
        missionTokens = PlayerPrefs.GetInt(
    MISSION_TOKEN_KEY,
    0
);
        lastMousePosition = Input.mousePosition;
        idleTimer = 0;
    }

    void Update()
    {
        UpdateIdleBonus();

        HandleMouseMovement();
        HandleClicks();
        HandleBlueIncome();
    }

    void HandleMouseMovement()
    {
        if (Input.mousePosition != lastMousePosition)
        {
            ResetIdleTimer();
            yellowCoins +=
    yellowPerMove *
    activeMultiplier *
    RandomEventManager.Instance.yellowMultiplier;
            lastMousePosition = Input.mousePosition;
            MissionManager.Instance?.AddMouseMove();
        }
    }

    void HandleClicks()
{
    if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
    {
        ResetIdleTimer();

        double amount =
    greenPerClick *
    activeMultiplier *
    RandomEventManager.Instance.greenMultiplier;

    if (RandomEventManager.Instance.gemStormActive)
{
    gems += 1;
    PlayerPrefs.SetFloat("GEMS", (float)gems);
    PlayerPrefs.Save();
}

        MissionManager.Instance?.AddClick();

        bool crit =
    RandomEventManager.Instance.criticalMadnessActive
    || Random.value < critChance;

        if (crit)
        {
            amount *= critMultiplier;

            Debug.Log("CRITICAL CLICK!");
        }

        greenCoins += amount;
        Vector2 pos = Input.mousePosition;

if (crit)
{
    FloatingTextManager.Instance.Show(
        "CRIT! +" + NumberFormatter.Format(amount),
        pos,
        Color.yellow
    );
    ParticleManager.Instance.SpawnCrit(pos);
}
else
{
    FloatingTextManager.Instance.Show(
        "+" + NumberFormatter.Format(amount),
        pos,
        Color.green
    );
    ParticleManager.Instance.SpawnNormal(pos);
}
    }
}

    void HandleBlueIncome()
    {
        double idleMultiplier =
    idleBonusActive
    ? idleBlueMultiplier
    : 1;

blueCoins +=
    bluePerSecond *
    activeMultiplier *
    idleMultiplier *
    RandomEventManager.Instance.blueMultiplier *
    Time.deltaTime;
    }

    public void ActivateBoost(double multiplier, float duration)
{
    if (activeBoostCoroutine != null)
        StopCoroutine(activeBoostCoroutine);

    activeBoostCoroutine = StartCoroutine(BoostRoutine(multiplier, duration));
}

    //public Coroutine activeBoostCoroutine;

    IEnumerator BoostRoutine(double multiplier, float duration)
{
    activeMultiplier = multiplier;
    boostDuration = duration;
    boostTimeLeft = duration;
    boostActive = true;

    OnBoostChanged?.Invoke();

    while (boostTimeLeft > 0)
    {
        boostTimeLeft -= Time.deltaTime;

        OnBoostChanged?.Invoke();

        yield return null;
    }

    activeMultiplier = 1;
    boostActive = false;

    OnBoostChanged?.Invoke();

    activeBoostCoroutine = null;
}
void OnEnable()
{
    StartCoroutine(WhiteCoinRoutine());
    StartCoroutine(RedCoinRoutine());
    StartCoroutine(DiceRoutine());
}
IEnumerator WhiteCoinRoutine()
{
    while (true)
    {
        yield return new WaitForSeconds(60f);

        whiteCoins += 1;

        SaveWhiteCoins();

        Debug.Log("+1 White Coin");
    }
}
public void SaveWhiteCoins()
{
    PlayerPrefs.SetFloat(WHITE_KEY, (float)whiteCoins);

    PlayerPrefs.Save();
}
public void SaveRedCoins()
{
    PlayerPrefs.SetFloat(RED_KEY, (float)redCoins);

    PlayerPrefs.Save();
}
public void SaveMissionTokens()
{
    PlayerPrefs.SetInt(
        MISSION_TOKEN_KEY,
        missionTokens
    );

    PlayerPrefs.Save();
}
IEnumerator RedCoinRoutine()
{
    while (true)
    {
        yield return new WaitForSeconds(100f);

        redCoins += 1;

        SaveRedCoins();

        Debug.Log("+1 Red Coin");
    }
}

void UpdateIdleBonus()
{
    idleTimer += Time.deltaTime;

    if (!idleBonusActive && idleTimer >= idleDelay)
    {
        idleBonusActive = true;

        Debug.Log("Idle Bonus Active!");
    }
}

void ResetIdleTimer()
{
    idleTimer = 0;

    if (idleBonusActive)
    {
        idleBonusActive = false;

        Debug.Log("Idle Bonus Ended");
    }
}

public void SaveFusionShards()
{
    PlayerPrefs.SetInt(
        "FusionShards",
        fusionShards
    );
}

public void SaveEnergy()
{
    PlayerPrefs.SetInt(
        "Energy",
        energy
    );
}

public void SaveDollars()
{
    PlayerPrefs.SetFloat(
        DOLLARS_KEY,
        (float)dollars
    );

    PlayerPrefs.Save();
}

public void SaveDice()
{
    PlayerPrefs.SetInt(
        DICE_KEY,
        dice
    );

    PlayerPrefs.Save();
}

IEnumerator DiceRoutine()
{
    while (true)
    {
        yield return new WaitForSeconds(300f);

        if (dice < maxDice)
        {
            dice++;

            SaveDice();

            Debug.Log(
                "+1 Dice"
            );
        }
    }
}

}