using UnityEngine;

public class ParticleManager : MonoBehaviour
{
    public static ParticleManager Instance;

    [Header("Prefabs")]
    public GameObject normalParticlePrefab;
    public GameObject critParticlePrefab;

    [Header("Settings")]
    public float spawnDistanceFromCamera = 10f;

    void Awake()
    {
        Instance = this;
    }

    // NORMAL CLICK
    public void SpawnNormal(Vector2 screenPosition)
    {
        Spawn(normalParticlePrefab, screenPosition);
    }

    // CRIT CLICK
    public void SpawnCrit(Vector2 screenPosition)
    {
        Spawn(critParticlePrefab, screenPosition);
    }

    // CORE SPAWN
    void Spawn(GameObject prefab, Vector2 screenPosition)
    {
        if (prefab == null)
        {
            Debug.LogWarning("Particle prefab is NULL!");
            return;
        }

        Camera cam = Camera.main;

        if (cam == null)
        {
            Debug.LogError("No Main Camera found!");
            return;
        }

        Vector3 screenPos = new Vector3(
            screenPosition.x,
            screenPosition.y,
            spawnDistanceFromCamera
        );

        Vector3 worldPos = cam.ScreenToWorldPoint(screenPos);

        worldPos.z = 0f;

        GameObject obj = Instantiate(prefab, worldPos, Quaternion.identity);

        obj.SetActive(true);

        Destroy(obj, 2f);
    }
}