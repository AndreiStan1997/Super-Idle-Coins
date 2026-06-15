using UnityEngine;
using System.Collections;
using TMPro;

public class RandomEventManager : MonoBehaviour
{
    public static RandomEventManager Instance;

    public TMP_Text eventText;

    public double yellowMultiplier = 1;
    public double greenMultiplier = 1;
    public double blueMultiplier = 1;
    public bool gemStormActive;
public bool criticalMadnessActive;
public bool goldenRainActive;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        StartCoroutine(EventLoop());
    }

    IEnumerator EventLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(300f); // 5 minute

            StartCoroutine(RandomEvent());
        }
    }

    IEnumerator RandomEvent()
{
    int eventId = Random.Range(0, 7);

    yellowMultiplier = 1;
    greenMultiplier = 1;
    blueMultiplier = 1;

    gemStormActive = false;
    criticalMadnessActive = false;
    goldenRainActive = false;

    switch (eventId)
    {
        // Mouse Rush
        case 0:
            yellowMultiplier = 3;

            eventText.text =
                " Mouse Rush!\nYellow Income x3";
            break;

        // Hyper Click
        case 1:
            greenMultiplier = 3;

            eventText.text =
                " Hyper Click!\nGreen Income x3";
            break;

        // Time Warp
        case 2:
            blueMultiplier = 3;

            eventText.text =
                " Time Warp!\nBlue Income x3";
            break;

        // Coin Frenzy
        case 3:
            yellowMultiplier = 2;
            greenMultiplier = 2;
            blueMultiplier = 2;

            eventText.text =
                " Coin Frenzy!\nAll Income x2";
            break;

        // Gem Storm
        case 4:
            gemStormActive = true;

            eventText.text =
                " Gem Storm!\n+1 Gem per Click";
            break;

        // Critical Madness
        case 5:
            criticalMadnessActive = true;

            eventText.text =
                " Critical Madness!\n100% Crit Chance";
            break;

        // Golden Rain
        case 6:
            goldenRainActive = true;

            yellowMultiplier = 10;

            eventText.text =
                " Golden Rain!\nYellow Income x10";
            break;
    }

    eventText.gameObject.SetActive(true);

    yield return new WaitForSeconds(60f);

    yellowMultiplier = 1;
    greenMultiplier = 1;
    blueMultiplier = 1;

    gemStormActive = false;
    criticalMadnessActive = false;
    goldenRainActive = false;

    eventText.gameObject.SetActive(false);
}
}