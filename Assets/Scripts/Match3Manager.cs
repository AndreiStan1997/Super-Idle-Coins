using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.Collections;

public class Match3Manager : MonoBehaviour
{
    [Header("Panel")]
public GameObject match3Panel;
    public static Match3Manager Instance;

    void Awake() => Instance = this;

    const int size = 5;

    public GameObject tilePrefab;
    public RectTransform boardParent;

    public TMP_Text resultText;

    MatchTile[,] board = new MatchTile[size, size];

    MatchTile firstTile;

    List<MatchTile> matchedTiles = new List<MatchTile>();

    public float tileSize = 100f;

    void Start()
    {
        GenerateBoard();
    }

    #region POSITION SYSTEM (UI CENTERED)

    Vector2 GetOffset()
    {
        float half = (size - 1) * tileSize * 0.5f;
        return new Vector2(-half, -half);
    }

    Vector2 GetPos(int x, int y)
    {
        return new Vector2(x * tileSize, y * tileSize) + GetOffset();
    }

    #endregion

    #region GENERATE

    void GenerateBoard()
    {
        for (int x = 0; x < size; x++)
        for (int y = 0; y < size; y++)
            CreateTile(x, y);
    }

    void CreateTile(int x, int y)
    {
        GameObject obj = Instantiate(tilePrefab, boardParent);

        MatchTile tile = obj.GetComponent<MatchTile>();

        tile.x = x;
        tile.y = y;

        tile.tileType = (TileType)Random.Range(0, 3);

        board[x, y] = tile;

        SetVisual(tile);

        Vector2 pos = GetPos(x, y);

        RectTransform rt = obj.GetComponent<RectTransform>();

        rt.anchoredPosition = pos;
        tile.targetPos = pos;
    }

    #endregion

    #region INPUT

    public void SelectTile(MatchTile tile)
    {
        if (firstTile == null)
        {
            firstTile = tile;
            Highlight(tile, true);
            return;
        }

        bool adjacent =
            Mathf.Abs(firstTile.x - tile.x) +
            Mathf.Abs(firstTile.y - tile.y) == 1;

        if (!adjacent)
        {
            Highlight(firstTile, false);
            firstTile = tile;
            Highlight(tile, true);
            return;
        }

        Highlight(firstTile, false);

        StartCoroutine(
    AnimateSwap(
        firstTile,
        tile
    )
);

        firstTile = null;
    }

    void Highlight(MatchTile t, bool s)
    {
        if (t == null) return;

        t.transform.localScale =
            s ? Vector3.one * 1.15f : Vector3.one;
    }

    #endregion

    #region SWAP

    void Swap(MatchTile a, MatchTile b)
    {
        TileType temp = a.tileType;
        a.tileType = b.tileType;
        b.tileType = temp;

        SetVisual(a);
        SetVisual(b);

        CheckMatches();
    }

    #endregion

    #region MATCH

    void CheckMatches()
    {
        matchedTiles.Clear();

        // HORIZONTAL
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size - 2; x++)
        {
            if (board[x, y] == null ||
                board[x + 1, y] == null ||
                board[x + 2, y] == null)
                continue;

            TileType t = board[x, y].tileType;

            if (board[x + 1, y].tileType == t &&
                board[x + 2, y].tileType == t)
            {
                Add(board[x, y]);
                Add(board[x + 1, y]);
                Add(board[x + 2, y]);
            }
        }

        // VERTICAL
        for (int x = 0; x < size; x++)
        for (int y = 0; y < size - 2; y++)
        {
            if (board[x, y] == null ||
                board[x, y + 1] == null ||
                board[x, y + 2] == null)
                continue;

            TileType t = board[x, y].tileType;

            if (board[x, y + 1].tileType == t &&
                board[x, y + 2].tileType == t)
            {
                Add(board[x, y]);
                Add(board[x, y + 1]);
                Add(board[x, y + 2]);
            }
        }

        if (matchedTiles.Count > 0)
            DestroyMatches();
    }

    void Add(MatchTile t)
    {
        if (t != null && !matchedTiles.Contains(t))
            matchedTiles.Add(t);
    }

    #endregion

    #region DESTROY + CASCADE

    void DestroyMatches()
    {
        int combo =
        Mathf.Max(1, matchedTiles.Count / 3);

        foreach (var t in matchedTiles)
        {
            if (t == null) continue;

            GiveReward(t.tileType, combo);

            board[t.x, t.y] = null;

            Destroy(t.gameObject);
        }

        matchedTiles.Clear();

        DropTiles();
        SpawnTiles();

        CheckMatches();
    }

    #endregion

    #region GRAVITY (UI SAFE)

    void DropTiles()
    {
        for (int x = 0; x < size; x++)
        {
            int emptyY = 0;

            for (int y = 0; y < size; y++)
            {
                if (board[x, y] != null)
                {
                    if (y != emptyY)
                    {
                        MatchTile t = board[x, y];

                        board[x, y] = null;
                        board[x, emptyY] = t;

                        t.x = x;
                        t.y = emptyY;

                        t.targetPos = GetPos(x, emptyY);
                    }

                    emptyY++;
                }
            }
        }
    }

    #endregion

    #region SPAWN

    void SpawnTiles()
    {
        for (int x = 0; x < size; x++)
        for (int y = 0; y < size; y++)
        {
            if (board[x, y] == null)
                CreateTile(x, y);
        }
    }

    #endregion

    #region VISUAL

    void SetVisual(MatchTile t)
    {
        switch (t.tileType)
        {
            case TileType.Yellow:
                t.image.color = Color.yellow;
                break;

            case TileType.Green:
                t.image.color = Color.green;
                break;

            case TileType.Blue:
                t.image.color = Color.blue;
                break;
        }
    }

    #endregion

    void GiveReward(TileType type, int combo)
{
    CurrencyManager cm =
        CurrencyManager.Instance;

    switch(type)
    {
        case TileType.Yellow:
        {
            double reward =
                cm.yellowPerMove *
                10 *
                combo;

            cm.yellowCoins += reward;

            resultText.text =
                "+" +
                NumberFormatter.Format(reward) +
                " Yellow";

            break;
        }

        case TileType.Green:
        {
            double reward =
                cm.greenPerClick *
                10 *
                combo;

            cm.greenCoins += reward;

            resultText.text =
                "+" +
                NumberFormatter.Format(reward) +
                " Green";

            break;
        }

        case TileType.Blue:
        {
            double reward =
                cm.bluePerSecond *
                10 *
                combo;

            cm.blueCoins += reward;

            resultText.text =
                "+" +
                NumberFormatter.Format(reward) +
                " Blue";

            break;
        }
    }
}

IEnumerator AnimateSwap(
    MatchTile a,
    MatchTile b)
{
    a.isMoving = true;
    b.isMoving = true;

    Vector2 aPos = a.targetPos;
    Vector2 bPos = b.targetPos;

    a.targetPos = bPos;
    b.targetPos = aPos;

    yield return new WaitForSeconds(0.2f);

    a.isMoving = false;
    b.isMoving = false;

    TileType temp = a.tileType;
    a.tileType = b.tileType;
    b.tileType = temp;

    SetVisual(a);
    SetVisual(b);

    CheckMatches();
}

public void Open()
{
    match3Panel.SetActive(true);
}

public void Close()
{
    match3Panel.SetActive(false);
}

}