using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillShockWave : GolemSkillManagerAbstract
{
    protected override void OnEnable()
    {
        base.OnEnable();
        this.golemSkillManager.BossCtrl.AnimatonManger.CallAnimation(transform.name);
    }
    public virtual void Spawner()
    {
        Vector3 pos = transform.position;
        Transform prefabObj = SkillSpawner.Instance.Spawn(transform.name, pos, Quaternion.identity);
        prefabObj.gameObject.SetActive(true);
    }

}
