using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SummonStonePillar : CoolDownSummon
{
    [Header("SummonStonePillar")]
    [SerializeField] protected int rangeSpawnX = 10;
    [SerializeField] protected int rangeSpawnY = 10;
    protected override void OnEnable()
    {
        base.OnEnable();
        this.golemSkillManager.BossCtrl.AnimatonManger.CallAnimation("Attack1");
        StartCoroutine(this.CoolDown());
    }
    protected override void Spawner()
    {
        Vector3 pos = PlayerHolder.Instance.GetRandomPointAroundPlayer(this.rangeSpawnX, this.rangeSpawnY);
        Transform prefabObj = SkillSpawner.Instance.Spawn(transform.name, pos, Quaternion.identity);
        prefabObj.gameObject.SetActive(true);
        
        this.skillIsReady = false;
    }

}
