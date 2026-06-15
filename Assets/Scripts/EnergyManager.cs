using UnityEngine;
using System.Collections;

public class EnergyManager : MonoBehaviour
{
    void Start()
    {
        StartCoroutine(EnergyRegen());
    }

    IEnumerator EnergyRegen()
    {
        while (true)
        {
            yield return new WaitForSeconds(60f);

            CurrencyManager cm =
                CurrencyManager.Instance;

            if (cm.energy <
                CurrencyManager.maxEnergy)
            {
                cm.energy++;

                cm.SaveEnergy();
            }
        }
    }
}