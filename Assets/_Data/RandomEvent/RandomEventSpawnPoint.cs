using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomEventSpawnPoint : SpawnerRuleCtrl
{
    [SerializeField] protected int limitObj = 4;
    [SerializeField] protected int currentObj = 0;
    [SerializeField] protected float timeSpawnPerObj;
    [SerializeField] protected int rangeSpawnX = 10;
    [SerializeField] protected int rangeSpawnY = 10;


    protected override void Start()
    {
        base.Start();
        InvokeRepeating(nameof(this.Spawning), this.timeSpawnPerObj, this.timeSpawnPerObj);
    }

    protected virtual void Spawning()
    {
        this.currentObj = RandomEventSpawner.Instance.LimitPrefab;
        if (this.currentObj > this.limitObj) return;
        this.ControlSpawn();
    }
    protected virtual void SpawnRandomPoint(int index1, int index2)
    {
        string _namePrefab = this.GetName(index1, index2);
        Vector3 pos = PlayerHolder.Instance.GetRandomPointAroundPlayer(this.rangeSpawnX,this.rangeSpawnY);
        Transform prefabObj = RandomEventSpawner.Instance.Spawn(_namePrefab, pos, Quaternion.identity);
        prefabObj.gameObject.SetActive(true);
    }


    //protected virtual Vector3 GetPos()
    //{
    //    Transform player = PlayerHolder.Instance.GetObj();
    //    float randX = Random.Range(-this.rangeSpawnX, this.rangeSpawnX);
    //    float randY = Random.Range(-this.rangeSpawnY, this.rangeSpawnY);

    //    Vector3 spawnPos = player.position + new Vector3(randX, randY, 0f);
    //    return spawnPos;
    //}
    protected virtual string GetName(int index1, int index2)
    {
        List<Transform> listPrefabs = RandomEventSpawner.Instance.GetListPrefabs();
        int _nameCurrent = Random.Range(0, listPrefabs.Count) == 0 ? index1 : index2;
        List<Transform> prefabs = RandomEventSpawner.Instance.GetListPrefabs();
        string namePrefab = prefabs[_nameCurrent].transform.name;

        return namePrefab;
    }
    protected override void ControlSpawn()
    {
        float timer = GameManager.Instance.TimerCtrl.GetTime();

        foreach (var rule in this.spawnRule)
        {
            if (timer >= rule.startTime && timer <= rule.endTime)
            {
                this.SpawnRandomPoint(rule.maxType, rule.minType);
                break;
            }
        }
    }
}
