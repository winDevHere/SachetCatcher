using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    [System.Serializable]
    public class SpawnEntry
    {
        public FallingItem prefab;
        [Min(0)] public float weight = 1;
    }

    [SerializeField] SpawnEntry[] items;
    [SerializeField] float spawnInterval = 1.5f;
    [SerializeField] float minInterval = 0.4f;
    [SerializeField] float fallSpeed = 3;
    [SerializeField] float maxFallSpeed = 10;
    [SerializeField] float difficultyRate = 0.05f;
    [SerializeField] float edgePadding = 0.5f;

    float timer;
    float halfWidth;
    float topY;
    float totalWeight;

    void Start()
    {
        Camera cam = Camera.main;
        halfWidth = cam.orthographicSize * cam.aspect - edgePadding;
        topY = cam.transform.position.y + cam.orthographicSize + 1;

        foreach (SpawnEntry e in items) totalWeight += e.weight;
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0;
            Spawn();

            spawnInterval = Mathf.Max(minInterval, spawnInterval - difficultyRate);
            fallSpeed = Mathf.Min(maxFallSpeed, fallSpeed + difficultyRate * 2);
        }
    }

    void Spawn()
    {
        float x = Random.Range(-halfWidth, halfWidth);
        FallingItem item = Instantiate(PickItem(), new Vector2(x, topY), Quaternion.identity);
        item.SetFallSpeed(fallSpeed);
    }

    FallingItem PickItem()
    {
        float roll = Random.Range(0f, totalWeight);
        foreach (SpawnEntry e in items)
        {
            if (roll < e.weight) return e.prefab;
            roll -= e.weight;
        }
        return items[0].prefab; // fallback, should never happen
    }
}