using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class BoostUI : MonoBehaviour
{
    public TMP_Text boostText;
    public Slider slider;

    CurrencyManager cm;

    void Start()
    {
        cm = CurrencyManager.Instance;

        cm.OnBoostChanged += UpdateUI;

        slider.value = 0;
    }

    void Update()
    {
        if (!cm.boostActive)
            return;

        slider.value = cm.boostTimeLeft / cm.boostDuration;
    }

    void UpdateUI()
    {
        if (!cm.boostActive)
        {
            boostText.text = "No Boost";
            slider.value = 0;
            return;
        }

        boostText.text =
            "x" + cm.activeMultiplier +
            " ACTIVE - " +
            Mathf.Ceil(cm.boostTimeLeft) + "s";
    }

    void OnDestroy()
    {
        cm.OnBoostChanged -= UpdateUI;
    }
}