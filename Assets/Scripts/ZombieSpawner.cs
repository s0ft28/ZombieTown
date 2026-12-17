using UnityEngine;
using UnityEngine.AI;

public class ZombieSpawner : MonoBehaviour
{
    [Header("References")]
    public GameObject zombiePrefab;
    public Transform player;
    [Tooltip("Optional parent so spawned zombies stay out of the object/building folders.")]
    public Transform zombieFolder;

    [Header("Map Bounds")]
    public Vector2 mapCenter = new Vector2(-3f, -2f);
    public Vector2 mapSize = new Vector2(54f, 35f);
    [Tooltip("How far inside the map border zombies appear.")]
    [SerializeField] float edgeInset = 1f;

    [Header("Spawning")]
    [SerializeField] float spawnInterval = 3f;
    [SerializeField] int maxZombies = 20;
    [Tooltip("Zombies won't spawn closer than this to the player.")]
    [SerializeField] float minDistanceFromPlayer = 10f;
    [Tooltip("How far the spawner searches for a NavMesh point near the chosen spot.")]
    [SerializeField] float navMeshSearchRadius = 2f;

    int aliveCount;
    float timer;

    void Start()
    {
        if (player == null)
        {
            var p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer > 0f || aliveCount >= maxZombies) return;

        if (TryGetSpawnPoint(out Vector2 pos))
        {
            Spawn(pos);
            timer = spawnInterval;
        }
    }

    void Spawn(Vector2 pos)
    {
        GameObject zombie = Instantiate(zombiePrefab, pos, Quaternion.identity, zombieFolder);
        aliveCount++;

        var tracker = zombie.AddComponent<SpawnTracker>();
        tracker.spawner = this;
    }

    public void OnZombieDestroyed() => aliveCount--;

    bool TryGetSpawnPoint(out Vector2 result)
    {
        Vector2 half = mapSize * 0.5f - Vector2.one * edgeInset;

        for (int i = 0; i < 10; i++)
        {
            Vector2 offset;
            switch (Random.Range(0, 4))
            {
                case 0:  offset = new Vector2(Random.Range(-half.x, half.x),  half.y); break; // top
                case 1:  offset = new Vector2(Random.Range(-half.x, half.x), -half.y); break; // bottom
                case 2:  offset = new Vector2( half.x, Random.Range(-half.y, half.y)); break; // right
                default: offset = new Vector2(-half.x, Random.Range(-half.y, half.y)); break; // left
            }

            Vector2 point = mapCenter + offset;

            if (player != null && Vector2.Distance(point, player.position) < minDistanceFromPlayer) continue;
            if (!NavMesh.SamplePosition(point, out NavMeshHit hit, navMeshSearchRadius, NavMesh.AllAreas)) continue;

            result = hit.position;
            return true;
        }

        result = default;
        return false;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(mapCenter, mapSize);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(mapCenter, mapSize - Vector2.one * edgeInset * 2f);
    }
}

public class SpawnTracker : MonoBehaviour
{
    [HideInInspector] public ZombieSpawner spawner;

    void OnDestroy()
    {
        if (spawner != null) spawner.OnZombieDestroyed();
    }
}