using UnityEngine;

public class PipeSpawnScript : MonoBehaviour
{
    public GameObject pipePrefab;
    public float spawnRate = 2f;
    public float padding = 0.5f; // distance from top/bottom of screen

    private float timer = 0f;

    // These are the prefab's min/max Y relative to its root transform
    private float localMinY;
    private float localMaxY;

    void Awake()
    {
        // Instantiate once to measure the bounds of the whole pipe pair
        GameObject temp = Instantiate(pipePrefab, Vector3.zero, Quaternion.identity);

        var renderers = temp.GetComponentsInChildren<SpriteRenderer>();
        Bounds b = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
            b.Encapsulate(renderers[i].bounds);

        localMinY = b.min.y - temp.transform.position.y;
        localMaxY = b.max.y - temp.transform.position.y;

        Destroy(temp);
    }

    void Start()
    {
        SpawnPipe();
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnRate)
        {
            SpawnPipe();
            timer = 0f;
        }
    }

    void SpawnPipe()
    {
        Camera cam = Camera.main;

        float camBottom = cam.ViewportToWorldPoint(new Vector3(0f, 0f, 0f)).y + padding;
        float camTop = cam.ViewportToWorldPoint(new Vector3(0f, 1f, 0f)).y - padding;

        // Solve for root Y such that:
        // rootY + localMinY >= camBottom
        // rootY + localMaxY <= camTop
        float minRootY = camBottom - localMinY;
        float maxRootY = camTop - localMaxY;

        float y = Random.Range(minRootY, maxRootY);

        Instantiate(pipePrefab, new Vector3(transform.position.x, y, 0f), Quaternion.identity);
    }
}