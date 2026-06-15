using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public LevelData[] levels;

    int currentLevel = 0;

    void Start()
    {
        ThemeManager.Instance.ApplyTheme(currentLevel);
    }

    void Update()
    {
        if (levels == null || levels.Length == 0)
            return;

        if (currentLevel >= levels.Length)
            return;

        CheckLevelComplete();
    }

    void CheckLevelComplete()
    {
        CurrencyManager cm = CurrencyManager.Instance;

        LevelData level = levels[currentLevel];

        bool completed = false;

        switch (level.goalType)
        {
            case LevelData.GoalType.Yellow:
                completed = cm.yellowCoins >= level.targetAmount;
                break;

            case LevelData.GoalType.Green:
                completed = cm.greenCoins >= level.targetAmount;
                break;

            case LevelData.GoalType.Blue:
                completed = cm.blueCoins >= level.targetAmount;
                break;
        }

        if (completed)
        {
            NextLevel();
        }
    }

    void NextLevel()
    {
        currentLevel++;
        ThemeManager.Instance.ApplyTheme(currentLevel);

        if (currentLevel >= levels.Length)
        {
            Debug.Log("GAME COMPLETED!");
            enabled = false;
            return;
        }

        Debug.Log("Next Level!");
    }

    public string GetCurrentObjective()
{
    if (levels == null || levels.Length == 0)
        return "No Levels";

    if (currentLevel >= levels.Length)
        return "GAME COMPLETED!";

    LevelData level = levels[currentLevel];

    return "Collect " +
           NumberFormatter.Format(level.targetAmount) +
           " " +
           level.goalType.ToString() +
           " Coins";
}
}