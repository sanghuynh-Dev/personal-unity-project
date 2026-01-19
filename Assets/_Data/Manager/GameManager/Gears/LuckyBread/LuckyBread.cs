using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LuckyBread : GearStatCtrl
{
    [Header("Lucky Bread Stat")]
    [SerializeField] protected string namePrefab = "Bread";
    [SerializeField] protected int rangeSpawnX = 10;
    [SerializeField] protected int rangeSpawnY = 10;
    [SerializeField] protected int limit = 3;
    public int currentPrefab;
    
    protected override void Start()
    {
        base.Start();
        InvokeRepeating(nameof(this.SpawnBread),1f, 3f);
    }
    protected override void OnEnable()
    {
        base.OnEnable();
        this.gearCtrl.LoadLuckyBread();
    }
    protected virtual void SpawnBread()
    {
        if (this.currentPrefab >= this.objNumber) return;
        Vector3 pos = this.GetPos();
        Quaternion rot = Quaternion.identity;
        Transform prefab = ItemSpawner.Instance.Spawn(this.namePrefab, pos, rot);
        prefab.gameObject.SetActive(true);
        this.currentPrefab++;
    }

    protected virtual Vector3 GetPos()
    {
        Transform player = PlayerHolder.Instance.GetObj();
        float randX = Random.Range(-rangeSpawnX, rangeSpawnX);
        float randY = Random.Range(-rangeSpawnY, rangeSpawnY);

        Vector3 spawnPos = player.position + new Vector3(randX, randY, 0f);
        return spawnPos;

    }
    //protected override string GetNameRes()
    //{
    //    return transform.name;
    //}
}
