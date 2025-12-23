using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyRandomSpawnPoint : SpawnerRuleCtrl
{
    [SerializeField] protected int limitEnemy = 4;
    [SerializeField] protected int currentEnemy = 0;
    [SerializeField] protected float timeSpawnPerEnemy;

    protected override void Start()
    {
        base.Start();
        InvokeRepeating(nameof(this.Spawning), this.timeSpawnPerEnemy, this.timeSpawnPerEnemy);
    }

    protected virtual void Spawning()
    {
        this.currentEnemy = EnemySpawner.Instance.LimitPrefab;
        if (this.currentEnemy >= this.limitEnemy) return;
        this.ControlSpawn();
    }
    protected virtual void SpawnRandomPoint(int index1, int index2)
    {
        string _namePrefab = this.GetName(index1, index2);
        Vector3 pos = SpawnPoint.Instance.RandomPoint();
        Transform prefabObj = EnemySpawner.Instance.Spawn(_namePrefab, pos, Quaternion.identity);
        this.HandleComponent(prefabObj);
        prefabObj.gameObject.SetActive(true);
    }
    
    protected virtual string GetName(int index1, int index2)
    {
        List<Transform> listPrefabs = EnemySpawner.Instance.GetListPrefabs();
        int _nameCurrent = Random.Range(0, listPrefabs.Count) == 0 ? index1 : index2;
        List<Transform> prefabs = EnemySpawner.Instance.GetListPrefabs();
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

    protected virtual void HandleComponent(Transform prefabObj)
    {
        prefabObj.GetComponent<EnemyCtrl>().EnemyFollowPlayer.enabled = true;
        prefabObj.GetComponent<EnemyCtrl>().AnglePlayer.enabled = true;
        prefabObj.GetComponent<EnemyCtrl>().EnemyImpact.enabled = true;
        prefabObj.GetComponent<EnemyCtrl>().EnemyPhysicCollider.OnOffCollider(true);
        prefabObj.GetComponent<EnemyCtrl>().FlipEnemy.enabled = true;
    }
}
