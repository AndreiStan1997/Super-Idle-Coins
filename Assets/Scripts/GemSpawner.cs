using UnityEngine;

public class GemSpawner : MonoBehaviour
{
    public GameObject gemPrefab;

    [Range(0f, 1f)]
    public float spawnChancePerSecond = 0.01f;

    public float gemLifetime = 6f;

    public RectTransform gemsCanvas;

    void Start()
    {
        //canvas = FindAnyObjectByType<Canvas>();

        InvokeRepeating(nameof(TrySpawnGem), 1f, 1f);
    }

    void TrySpawnGem()
    {
        if (Random.value > spawnChancePerSecond)
            return;

        SpawnGem();
    }

    void SpawnGem()
    {
        GameObject gem = Instantiate(gemPrefab, gemsCanvas);

        RectTransform rect = gem.GetComponent<RectTransform>();

        float x = Random.Range(100f, Screen.width - 100f);
        float y = Random.Range(100f, Screen.height - 100f);

        rect.position = new Vector2(x, y);

        Destroy(gem, gemLifetime);
    }
}