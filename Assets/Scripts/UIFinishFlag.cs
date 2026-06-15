using UnityEngine;

public class UIFinishFlag : MonoBehaviour
{
    RectTransform rt;
    RectTransform player;

    void Start()
    {
        rt = GetComponent<RectTransform>();

        player = FindAnyObjectByType<UIPlatformerPlayer>()
    .GetComponent<RectTransform>();
    }

    void Update()
    {
        if (Vector2.Distance(rt.anchoredPosition, player.anchoredPosition) < 60f)
        {
            Finish();
        }
    }

    void Finish()
{
    MiniPlatformerManager.Instance.Close();
    MiniPlatformerManager.Instance.ResetLevel();
}
}