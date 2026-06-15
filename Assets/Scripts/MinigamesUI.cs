using UnityEngine;

public class MinigamesUI : MonoBehaviour
{
    public GameObject minigamesPanel;

    public void Open()
    {
        minigamesPanel.SetActive(true);
    }

    public void Close()
    {
        minigamesPanel.SetActive(false);
    }
}