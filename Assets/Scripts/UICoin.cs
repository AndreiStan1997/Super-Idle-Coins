using UnityEngine;

public class UICoin : MonoBehaviour
{
    public TileType coinType;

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
        if (Vector2.Distance(rt.anchoredPosition, player.anchoredPosition) < 40f)
        {
            Collect();
        }
    }

    void Collect()
    {
        MiniPlatformerManager.Instance.CollectCoin(coinType);
        gameObject.SetActive(false);
    }
}