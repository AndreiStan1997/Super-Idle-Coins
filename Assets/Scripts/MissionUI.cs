using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class MissionUI : MonoBehaviour
{
    public TMP_Text moveText;
    public TMP_Text clickText;
    public TMP_Text waitText;

    public Button moveButton;
    public Button clickButton;
    public Button waitButton;

    void Update()
    {
        MissionManager mm = MissionManager.Instance;

        moveText.text =
            mm.mouseMoves + "/10000";

        clickText.text =
            mm.clicks + "/600";

        waitText.text =
            Mathf.FloorToInt(mm.waitTime) + "/240";

        moveButton.interactable =
            mm.mouseMoves >= 10000;

        clickButton.interactable =
            mm.clicks >= 600;

        waitButton.interactable =
            mm.waitTime >= 240;
    }
}