using UnityEngine;

public class ShopUI : MonoBehaviour
{
    public GameObject shopPanel;

    bool isOpen = false;

    void Start()
    {
        shopPanel.SetActive(false);
    }

    public void ToggleShop()
    {
        isOpen = !isOpen;

        shopPanel.SetActive(isOpen);
    }

    public void CloseShop()
    {
        isOpen = false;

        shopPanel.SetActive(false);
    }
}