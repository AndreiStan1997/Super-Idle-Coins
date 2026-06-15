using UnityEngine;
using TMPro;

[CreateAssetMenu(menuName = "Idle Game/Theme")]
public class ThemeData : ScriptableObject
{
    [Header("Background")]
    public Sprite backgroundSprite;

    [Header("Currency Icons")]
    public Sprite yellowIcon;
    public Sprite greenIcon;
    public Sprite blueIcon;
    public Sprite whiteIcon;
    public Sprite redIcon;
    public Sprite gemIcon;

    [Header("Text Colors")]
    public Color yellowColor;
    public Color greenColor;
    public Color blueColor;
    public Color whiteColor;
    public Color redColor;
    public Color gemColor;
}