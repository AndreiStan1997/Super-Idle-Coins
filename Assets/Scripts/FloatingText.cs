using UnityEngine;
using TMPro;

public class FloatingText : MonoBehaviour
{
    public float moveSpeed = 100f;

    public float lifetime = 1f;

    TMP_Text text;

    CanvasGroup canvasGroup;

    void Awake()
    {
        text = GetComponent<TMP_Text>();

        canvasGroup = gameObject.AddComponent<CanvasGroup>();
    }

    public void Setup(string message, Color color)
    {
        text.text = message;

        text.color = color;
    }

    void Update()
    {
        transform.position += Vector3.up * moveSpeed * Time.deltaTime;

        lifetime -= Time.deltaTime;

        canvasGroup.alpha = lifetime;

        if (lifetime <= 0)
        {
            Destroy(gameObject);
        }
    }
}