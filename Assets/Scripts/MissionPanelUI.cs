using UnityEngine;

public class MissionPanelUI : MonoBehaviour
{
    public GameObject missionPanel;

    bool isOpen;

    void Start()
    {
        missionPanel.SetActive(false);
    }

    public void TogglePanel()
    {
        isOpen = !isOpen;

        missionPanel.SetActive(isOpen);
    }

    public void OpenPanel()
    {
        isOpen = true;

        missionPanel.SetActive(true);
    }

    public void ClosePanel()
    {
        isOpen = false;

        missionPanel.SetActive(false);
    }
}