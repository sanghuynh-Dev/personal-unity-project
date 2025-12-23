using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnEnemyRun : MonoBehaviourCtrl
{
    [SerializeField] protected Transform pointSpawn;
    [SerializeField] protected float expandSpawnArea = 10f;

    protected override void Start()
    {
        base.Start();
        InvokeRepeating(nameof(this.Spawn), 5f, 5f);
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadPointSpawn();
    }
    protected virtual void LoadPointSpawn()
    {
        if (this.pointSpawn != null) return;
        this.pointSpawn = transform.Find("PointSpawn");
    }
    protected virtual void Spawn()
    {
        string namePrefab = this.GetName();
        Vector3 pos = this.EvenNumberSpawnPoint(this.pointSpawn);
        Transform prefab = EnemySpawner.Instance.Spawn(namePrefab, pos, Quaternion.identity);
        prefab.gameObject.SetActive(true);
    }

    protected virtual Vector3 EvenNumberSpawnPoint(Transform spawnPoint)
    {
        float xMin = spawnPoint.position.x - this.expandSpawnArea;
        float xMax = spawnPoint.position.x + this.expandSpawnArea;

        float randomX = Random.Range(xMin, xMax);
        Vector3 pos = new Vector3(randomX, spawnPoint.position.y, spawnPoint.position.z);
        return pos;
    }
    protected virtual string GetName()
    {
        List<Transform> prefabs = EnemySpawner.Instance.Prefabs;
        int name = Random.Range(0, prefabs.Count);
        return prefabs[name].name;
    }
}
