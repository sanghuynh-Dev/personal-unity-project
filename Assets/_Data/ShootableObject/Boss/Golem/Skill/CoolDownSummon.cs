using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoolDownSummon : GolemSkillManagerAbstract
{
    [SerializeField] protected bool skillIsReady;
    [SerializeField] protected float skillUsageTime = 30f;
    [SerializeField] protected float timePerWaveSpawn = 6f;
    [SerializeField] protected float duration;
    protected virtual IEnumerator CoolDown()
    {
        this.duration = 0f;
        while (true)
        {
            this.duration += Time.deltaTime;
            if (this.duration >= this.skillUsageTime) this.golemSkillManager.EndSkill();
            yield return null;
        }
    }
    public virtual IEnumerator CountDownSkill()
    {
        while (true)
        {
            if (!this.skillIsReady)
            {
                yield return new WaitForSeconds(this.timePerWaveSpawn);
                this.skillIsReady = true;
                this.Spawner();
            }

            yield return null;
        }
    }
    public virtual void UseSkill()
    {
        StartCoroutine(this.CountDownSkill());
    }
    protected virtual void Spawner() { }
}
