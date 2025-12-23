using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnPoint : MonoBehaviourCtrl
{
    protected static SpawnPoint instance;
    public static SpawnPoint Instance => instance;
   
    [SerializeField] protected List<Transform> listSpawnPoint;
    [SerializeField] protected float expandSpawnArea = 10f;
    protected override void Awake()
    {
        base.Awake();
        if (SpawnPoint.instance != null) Debug.Log("only one singleton");
        SpawnPoint.instance = this;
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadSpawnPoint();
    }
    protected virtual void LoadSpawnPoint()
    {
        if (this.listSpawnPoint.Count > 0) return;
        foreach(Transform child in transform)
        {
            this.listSpawnPoint.Add(child);
        }
    }

    public virtual Vector3 RandomPoint()
    {
        int index = Random.Range(0, this.listSpawnPoint.Count);
        Transform spawnPoint = this.listSpawnPoint[index];
        int divideIndex = index % 2;
        if (divideIndex == 0) return this.EvenNumberSpawnPoint(spawnPoint);
        if (divideIndex != 0) return this.OddNumberSpawnPoint(spawnPoint);
        return Vector3.zero;
    }

    protected virtual Vector3 EvenNumberSpawnPoint(Transform spawnPoint)
    {
        float xMin = spawnPoint.position.x - this.expandSpawnArea;
        float xMax = spawnPoint.position.x + this.expandSpawnArea;

        float randomX = Random.Range(xMin, xMax);
        Vector3 pos = new Vector3(randomX, spawnPoint.position.y, spawnPoint.position.z);
        return pos;
    }
    protected virtual Vector3 OddNumberSpawnPoint(Transform spawnPoint)
    {
        float yMin = spawnPoint.position.y - this.expandSpawnArea;
        float yMax = spawnPoint.position.y + this.expandSpawnArea;

        float randomY = Random.Range(yMin, yMax);
        Vector3 pos = new Vector3(spawnPoint.position.x, randomY, spawnPoint.position.z);
        return pos;
    }

}
