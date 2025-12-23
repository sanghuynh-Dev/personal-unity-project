using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillSummonMonster : CoolDownSummon
{
    [Header("SkillSummonMonster")]
    [SerializeField] protected int limit = 14;
    [SerializeField] protected string namePrefab = "Pebble";
    protected override void OnEnable()
    {
        base.OnEnable();
        this.golemSkillManager.BossCtrl.AnimatonManger.CallAnimation(transform.name);
        StartCoroutine(this.CoolDown());
    }
   
    protected override void Spawner()
    {
        string name = this.namePrefab;

        for (int i = 0; i < this.limit; i++)
        {
            float randX = Random.Range(-6f, 6f);
            float randY = Random.Range(-6f, 6f);

            Vector3 spawnPos = transform.position + new Vector3(randX, randY, 0f);

            Transform prefabObj = EnemySpawner.Instance.Spawn(name, spawnPos, Quaternion.identity);
            prefabObj.gameObject.SetActive(true);
        }
        this.skillIsReady = false;
    }
}
