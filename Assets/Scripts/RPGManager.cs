using UnityEngine;
using TMPro;
using System.Collections.Generic;
using UnityEngine.UI;

public class RPGManager : MonoBehaviour
{
    public static RPGManager Instance;

    void Awake()
    {
        Instance = this;
    }

    public Slider hpBar;

public Slider xpBar;

    [Header("Monsters")]
    public List<MonsterData> monsters =
        new List<MonsterData>();

    public Image monsterImage;

        [Header("Player")]
    public int level = 1;

    public double xp;

    public double attack = 1;

        [Header("UI")]
    public TMP_Text monsterNameText;

    public TMP_Text hpText;

    public TMP_Text levelText;

    public TMP_Text xpText;

    public TMP_Text attackText;

    public TMP_Text resultText;

    public GameObject rpgPanel;

        int currentMonsterIndex;

    double currentHP;

    float hpFill;
float xpFill;

float hpTarget;
float xpTarget;

    void Start()
{
    LoadMonster();
}

void LoadMonster()
{
    if (monsters.Count == 0)
        return;

    MonsterData monster =
        monsters[currentMonsterIndex];

    currentHP =
        monster.maxHP;

    UpdateUI();

    hpFill = (float)monster.maxHP;
hpTarget = hpFill;

hpBar.maxValue = (float)monster.maxHP;
hpBar.value = hpFill;
}

void UpdateUI()
{
    MonsterData monster =
        monsters[currentMonsterIndex];

    hpBar.maxValue =
    (float)monster.maxHP;

hpTarget = (float)currentHP;

    monsterNameText.text =
        monster.monsterName;

    monsterImage.sprite =
    monster.monsterSprite;

    hpText.text =
        NumberFormatter.Format(currentHP)
        + " / " +
        NumberFormatter.Format(monster.maxHP);

    levelText.text =
        "Level: " + level;

    xpText.text =
    "XP: " +
    NumberFormatter.Format(xp) +
    " / " +
    NumberFormatter.Format(GetRequiredXP());

    xpBar.maxValue =
    (float)GetRequiredXP();

xpTarget = (float)xp;

    attackText.text =
        "Attack: " +
        NumberFormatter.Format(attack);
}

public void AttackMonster()
{
    currentHP -= attack;
hpTarget = (float)currentHP;

    if (currentHP <= 0)
    {
        KillMonster();
    }

    UpdateUI();
}

void KillMonster()
{
    MonsterData monster =
        monsters[currentMonsterIndex];

    CurrencyManager cm =
        CurrencyManager.Instance;

            double yellow =
        cm.yellowPerMove *
        monster.yellowReward;

    cm.yellowCoins += yellow;

        double green =
        cm.greenPerClick *
        monster.greenReward;

    cm.greenCoins += green;

        double blue =
        cm.bluePerSecond *
        monster.blueReward;

    cm.blueCoins += blue;

        xp += monster.xpReward;
        xpTarget = (float)xp;

            resultText.text =
        "Defeated " +
        monster.monsterName;

            currentMonsterIndex++;

    if (currentMonsterIndex >=
        monsters.Count)
    {
        currentMonsterIndex = 0;
    }

        CheckLevelUp();

    LoadMonster();
}

void CheckLevelUp()
{
    while (xp >= GetRequiredXP())
    {
        xp -= GetRequiredXP();

        level++;

        attack++;

        resultText.text =
            "LEVEL UP!";
    }
}

double GetRequiredXP()
{
    return 10 * level * level;
}

public void Open()
{
    rpgPanel.SetActive(true);
}

public void Close()
{
    rpgPanel.SetActive(false);
}

void Update()
{
    AnimateBars();
}

void AnimateBars()
{
    hpFill = Mathf.Lerp(
        hpFill,
        hpTarget,
        Time.deltaTime * 8f
    );

    xpFill = Mathf.Lerp(
        xpFill,
        xpTarget,
        Time.deltaTime * 8f
    );

    hpBar.value = hpFill;
    xpBar.value = xpFill;
}

}