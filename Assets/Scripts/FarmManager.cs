using UnityEngine;
using TMPro;

public class FarmManager : MonoBehaviour
{
    public static FarmManager Instance;

    void Awake()
    {
        Instance = this;
    }

    public GameObject farmPanel;

    public TMP_Text seedsText;

    public int seeds = 10;
    public int maxSeeds = 10;

    float timer;

    void Update()
    {
        if(seeds >= maxSeeds)
            return;

        timer += Time.deltaTime;

        if(timer >= 300f) // 5 minute
        {
            timer = 0;

            seeds++;

            UpdateUI();
        }
    }

    public bool SpendSeeds(int amount)
    {
        if(seeds < amount)
            return false;

        seeds -= amount;

        UpdateUI();

        return true;
    }

    void Start()
    {
        UpdateUI();
    }

    public void UpdateUI()
    {
        seedsText.text =
            seeds + "/" + maxSeeds;
    }

    public void Open()
{
    farmPanel.SetActive(true);
}

public void Close()
{
    farmPanel.SetActive(false);
}
}