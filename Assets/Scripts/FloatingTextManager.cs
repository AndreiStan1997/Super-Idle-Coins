using UnityEngine;

public class FloatingTextManager : MonoBehaviour
{
    public static FloatingTextManager Instance;

    public GameObject floatingTextPrefab;

    [Header("Assign Canvas_UI here")]
    public Canvas canvas;

    void Awake()
    {
        Instance = this;
    }

    public void Show(string message, Vector2 screenPosition, Color color)
    {
        GameObject obj = Instantiate(
            floatingTextPrefab,
            canvas.transform
        );

        RectTransform rect = obj.GetComponent<RectTransform>();

        rect.position = screenPosition;

        FloatingText text = obj.GetComponent<FloatingText>();

        text.Setup(message, color);
    }
}