using UnityEngine;

public class MissionManager : MonoBehaviour
{
    public static MissionManager Instance;

    [Header("Progress")]
    public int mouseMoves;
    public int clicks;
    public float waitTime;

    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        waitTime += Time.deltaTime;
    }

    public void AddMouseMove()
    {
        mouseMoves++;
    }

    public void AddClick()
    {
        clicks++;
    }

    public void ClaimMouseMission()
    {
        if (mouseMoves < 10000)
            return;

        GiveReward();

        mouseMoves = 0;
    }

    public void ClaimClickMission()
    {
        if (clicks < 600)
            return;

        GiveReward();

        clicks = 0;
    }

    public void ClaimWaitMission()
    {
        if (waitTime < 240)
            return;

        GiveReward();

        waitTime = 0;
    }

    void GiveReward()
    {
        CurrencyManager cm = CurrencyManager.Instance;

        cm.whiteCoins += 5;
        cm.redCoins += 5;
        cm.gems += 5;
        cm.missionTokens++;

        cm.SaveMissionTokens();

        cm.SaveWhiteCoins();
        cm.SaveRedCoins();
        PlayerPrefs.SetFloat(
        "GEMS",
        (float)cm.gems
    );

    PlayerPrefs.Save();
    }
}