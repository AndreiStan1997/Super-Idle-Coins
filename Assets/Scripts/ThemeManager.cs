using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ThemeManager : MonoBehaviour
{
    public static ThemeManager Instance;

    [Header("Themes")]
    public ThemeData[] themes;

    [Header("UI")]
    public Image background;

    public Image yellowIcon;
    public Image greenIcon;
    public Image blueIcon;
    public Image whiteIcon;
    public Image redIcon;
    public Image gemIcon;

    public TMP_Text yellowText;
    public TMP_Text greenText;
    public TMP_Text blueText;
    public TMP_Text whiteText;
    public TMP_Text redText;
    public TMP_Text gemsText;

    void Awake()
    {
        Instance = this;
    }

    public void ApplyTheme(int levelIndex)
    {
        if (levelIndex >= themes.Length)
            levelIndex = themes.Length - 1;

        ThemeData theme = themes[levelIndex];

        background.sprite = theme.backgroundSprite;

        yellowIcon.sprite = theme.yellowIcon;
        greenIcon.sprite = theme.greenIcon;
        blueIcon.sprite = theme.blueIcon;
        whiteIcon.sprite = theme.whiteIcon;
        redIcon.sprite = theme.redIcon;
        gemIcon.sprite = theme.gemIcon;

        yellowText.color = theme.yellowColor;
        greenText.color = theme.greenColor;
        blueText.color = theme.blueColor;
        whiteText.color = theme.whiteColor;
        redText.color = theme.redColor;
        gemsText.color = theme.gemColor;
    }
}