using UnityEngine;
using UnityEngine.UI;

public class MatchTile : MonoBehaviour
{
    public int x;
    public int y;

    public TileType tileType;

    public Image image;

    public Vector2 targetPos;

    RectTransform rt;

    void Awake()
    {
        rt = GetComponent<RectTransform>();
        image = GetComponent<Image>();
    }

    void Update()
    {
        rt.anchoredPosition = Vector2.Lerp(
            rt.anchoredPosition,
            targetPos,
            Time.deltaTime * 12f
        );
    }

    public void ClickTile()
    {
        Match3Manager.Instance.SelectTile(this);
    }

    public bool isMoving;

}