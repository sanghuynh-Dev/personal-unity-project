using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapGenarator : MonoBehaviourCtrl
{
    [SerializeField] protected List<Transform> allChunks;
    [SerializeField] protected MapSpawner mapSpawner;
    public Transform player;
    public int chunkSize = 21;

    private Vector2Int currentChunkCoord = Vector2Int.zero;
    private Dictionary<Vector2Int, GameObject> spawnedChunks = new ();
    private Dictionary<Vector2Int, GameObject> activeChunks = new Dictionary<Vector2Int, GameObject>();
    private List<Vector2Int> directions = new List<Vector2Int> {Vector2Int.left, Vector2Int.right, Vector2Int.up, Vector2Int.down };

    public int maxDistance = 3;

  
    protected override void Start()
    {
        this.LoadPlayer();
        this.CallSpawnChunk(Vector2Int.zero);
    }
    void Update()
    {
        this.PosCalculationPlayer();
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadMapSpawner();
        this.LoadListChunk();
        //this.LoadPlayer();
    }

    protected virtual void LoadPlayer()
    {
        if (this.player != null) return;
        this.player = PlayerHolder.Instance.GetObj();
    }
    protected virtual void LoadMapSpawner()
    {
        if (this.mapSpawner != null) return;
        this.mapSpawner = transform.GetComponent<MapSpawner>();
    }
    protected virtual void LoadListChunk()
    {
        if (this.allChunks.Count != 0) return;

        this.allChunks = new List<Transform>(this.mapSpawner.Prefabs);
       
    }
    protected virtual void PosCalculationPlayer()
    {
        Vector2Int playerCoord = new Vector2Int(
          Mathf.FloorToInt(player.position.x / chunkSize),
          Mathf.FloorToInt(player.position.y / chunkSize)
      );
        if (playerCoord != currentChunkCoord)
        {
            this.CallSpawnChunk(playerCoord);
        }
    }
    protected virtual void CallSpawnChunk(Vector2Int playerCoord)
    {
        currentChunkCoord = playerCoord;
        SpawnChunkAt(currentChunkCoord);

         for (int x = -2; x <= 2; x++)
            for (int y = -2; y <= 2; y++)
                  SpawnChunkAt(currentChunkCoord + new Vector2Int(x, y));

        this.DespawnChunk();
    }

    protected virtual void DespawnChunk()
    {
        List<Vector2Int> toRemove = new List<Vector2Int>();
        foreach (var pair in spawnedChunks)
        {
            int dist = Mathf.Abs(pair.Key.x - currentChunkCoord.x) + Mathf.Abs(pair.Key.y - currentChunkCoord.y);
            if (dist > maxDistance)
            {
                this.mapSpawner.Despawn(pair.Value.transform);
                toRemove.Add(pair.Key);
                //spawnedChunks.Remove(pair.Key);
            }
        }

        foreach (var key in toRemove)
            spawnedChunks.Remove(key);
    }
    protected virtual void SpawnChunkAt(Vector2Int coord)
    {
        if (spawnedChunks.ContainsKey(coord)) return;
        Transform prefab = this.GetPrefab(coord);
        Vector3 pos = new Vector3(coord.x * chunkSize, coord.y * chunkSize, 0);
        Transform instance = this.mapSpawner.Spawn(prefab.name, pos, Quaternion.identity);
        instance.gameObject.SetActive(true);
        //activeChunks.Add(coord, instance.gameObject);
        spawnedChunks.Add(coord, instance.gameObject);
    }

    protected virtual Transform GetPrefab(Vector2Int pos)
    {
        List<Transform> candidates = new List<Transform>(this.allChunks);

        for (int x = -1; x <= 1; x++)
            for (int y = -1; y <= 1; y++)
            {
                Vector2Int neighborPos = pos + new Vector2Int(x, y);
                if (this.spawnedChunks.ContainsKey(neighborPos))
                {
                    GameObject neighbor = this.spawnedChunks[neighborPos];
                    candidates.RemoveAll(c => c.name == neighbor.name);
                }
            }

       
        if (candidates.Count == 0)
            candidates = new List<Transform>(this.allChunks);

        return candidates[Random.Range(0, candidates.Count)];

        //foreach ( Vector2Int dir in this.directions)
        //{
        //    Vector2Int neighborPos = pos + dir;
        //    if (this.spawnedChunks.ContainsKey(neighborPos))
        //    {
        //        GameObject neighbor = this.spawnedChunks[neighborPos];
        //        candidates.RemoveAll(c => c.name == neighbor.name);
        //    }
        //}
    }

}

