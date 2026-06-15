using UnityEngine;
using TMPro;
using UnityEngine.UI;


public enum PlotState
{
    Empty,
    Growing,
    Ready
}


public class FarmPlot : MonoBehaviour
{
    public TMP_Text stateText;
    public TMP_Text timerText;
    public Button actionButton;
    public GameObject cropSelectPanel;
    

    public PlotState state =
        PlotState.Empty;

    float growTime;
    float timer;

    int seedCost;

    public CropType cropType;
    CropType currentCrop;

    void Start()
    {
        SetupCrop();
        Refresh();
    }

    void Update()
    {
        if(state == PlotState.Growing)
        {
            timer -= Time.deltaTime;

            timerText.text =
                Mathf.Ceil(timer).ToString();

            if(timer <= 0)
            {
                state = PlotState.Ready;

                Refresh();
            }
        }
    }

    public void ClickButton()
    {
        switch(state)
        {
            case PlotState.Empty:
    OpenCropSelection();
    break;

            case PlotState.Ready:
                Collect();
                break;
        }
    }

    void Plant()
    {
        state = PlotState.Growing;

        timer = growTime;

        Refresh();
    }

    void Collect()
    {
        CollectReward();

        state = PlotState.Empty;

        Refresh();
    }

    void Refresh()
    {
        switch(state)
        {
            case PlotState.Empty:

                stateText.text =
    "Empty Plot";

                timerText.text = "";

                actionButton.GetComponentInChildren<TMP_Text>().text =
                    "Plant";

                break;

            case PlotState.Growing:

                stateText.text =
    currentCrop + " Growing";

                break;

            case PlotState.Ready:

                stateText.text =
    currentCrop + " Ready";

                timerText.text = "";

                actionButton.GetComponentInChildren<TMP_Text>().text =
                    "Collect";

                break;
        }
    }

    void SetupCrop()
{
    switch(currentCrop)
    {
        case CropType.Wheat:

            growTime = 30f;
            seedCost = 1;

            break;

        case CropType.Carrot:

            growTime = 120f;
            seedCost = 2;

            break;

        case CropType.CrystalFlower:

            growTime = 300f;
            seedCost = 3;

            break;
    }
}

void CollectReward()
{
    CurrencyManager cm =
        CurrencyManager.Instance;

    switch(currentCrop)
    {
        case CropType.Wheat:

            cm.yellowCoins +=
                1000 * cm.yellowPerMove;

            break;

        case CropType.Carrot:

            cm.greenCoins +=
                100 * cm.greenPerClick;

            break;

        case CropType.CrystalFlower:

            cm.blueCoins +=
                60 * cm.bluePerSecond;

            break;
    }
}

void OpenCropSelection()
{
    cropSelectPanel.SetActive(true);
}

public void PlantWheat()
{
    SelectCrop(CropType.Wheat);
}

public void PlantCarrot()
{
    SelectCrop(CropType.Carrot);
}

public void PlantCrystalFlower()
{
    SelectCrop(CropType.CrystalFlower);
}

void SelectCrop(CropType crop)
{
    currentCrop = crop;

    SetupCrop();

    if(!FarmManager.Instance
        .SpendSeeds(seedCost))
    {
        return;
    }

    cropSelectPanel.SetActive(false);

    Plant();
}



}