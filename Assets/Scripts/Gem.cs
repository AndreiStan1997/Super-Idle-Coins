using UnityEngine;

public class Gem : MonoBehaviour
{
    public int gemValue = 1;

    public void CollectGem()
    {
        CurrencyManager.Instance.gems += gemValue;

PlayerPrefs.SetFloat(
    "GEMS",
    (float)CurrencyManager.Instance.gems
);

PlayerPrefs.Save();

        Destroy(gameObject);
    }
}