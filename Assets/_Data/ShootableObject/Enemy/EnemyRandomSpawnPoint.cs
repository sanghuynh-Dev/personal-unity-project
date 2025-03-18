using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyRandomSpawnPoint : EnemyAbstractCtrl
{
    [SerializeField] protected float delayTime =1f;
    [SerializeField] protected float timer =1f;
    [SerializeField] protected int limitEnemy = 4;
    [SerializeField] protected int currentEnemy = 0;

    protected override void Start()
    {
        base.Start();
        InvokeRepeating(nameof(this.Spawning), 1f, 1f);
    }

    protected virtual void Spawning()
    {
        this.currentEnemy = EnemySpawner.Instance.LimitPrefab;
        if (this.currentEnemy >= this.limitEnemy) return;
        this.ControlSpawn();
    }

    protected virtual void SpawnRandomPoint(int index1, int index2)
    {
        string _namePrefab = this.GetName(index1,index2);
        Vector3 pos = SpawnPoint.Instance.RandomPoint();
        Transform prefabObj = EnemySpawner.Instance.Spawn(_namePrefab, pos, Quaternion.identity);
        prefabObj.gameObject.SetActive(true);
    }

    protected virtual string GetName(int index1, int index2)
    {
        int _nameCurrent = Random.Range(0, 2) == 0 ? index1 : index2 ;
        List<Transform> prefabs = EnemySpawner.Instance.GetListPrefabs();
        string namePrefab = prefabs[_nameCurrent].transform.name;
       
        return namePrefab;
    }

    protected virtual void ControlSpawn()
    {
        float timer = GameManager.Instance.TimerCtrl.GetTime();

        if (timer < 30f) this.SpawnRandomPoint(0,0);
        if (timer >= 30f) this.SpawnRandomPoint(0,1);
    }
}
