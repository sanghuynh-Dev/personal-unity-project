using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossSpawner : SpawnerSingleton<BossSpawner>
{
    public string objName = "Enemy_1_Boss";
    private bool isSpawn = false;
    [SerializeField] protected float timeSpawnBoss1 = 600f;
    [SerializeField] protected float timeSpawnBoss2 = 600f;
    protected virtual void SpawnBoss(int type)
    {
        Vector3 pos = SpawnPoint.Instance.RandomPoint();
        Transform prefab = Spawn(this.GetName(type), pos, Quaternion.identity);
        prefab.gameObject.SetActive(true);
        this.isSpawn = true;
    }

    public virtual void TimeSpawn(float time)
    {
        if (time >= this.timeSpawnBoss1 && !this.isSpawn) this.SpawnBoss(0);
        if (time >= this.timeSpawnBoss2 && !this.isSpawn) this.SpawnBoss(1);
    }

    protected virtual string GetName(int type)
    {
        List<Transform> listPrefabs = BossSpawner.Instance.GetListPrefabs();
        return listPrefabs[type].name;
        
    }
}
