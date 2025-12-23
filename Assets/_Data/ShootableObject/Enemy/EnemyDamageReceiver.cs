using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDamageReceiver : DamageReceiver
{
    [SerializeField] protected EnemyCtrl enemyCtrl;
    public EnemyCtrl EnemyCtrl => enemyCtrl;
    [SerializeField] protected float baseTimerPerLevel;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadEnemyCtrl();
    }

    protected virtual void LoadEnemyCtrl()
    {
        if (this.enemyCtrl != null) return;
        this.enemyCtrl = transform.parent.GetComponent<EnemyCtrl>();
        Debug.Log(transform.name + ": LoadEnemyCtrl", gameObject);
    }
   
    // --> blood increases over time
    public override void ReBorn()
    {
        float levelUp = 0f;
        float baseHp = this.enemyCtrl.ShootableObjectSO.maxHp;
        float timer = GameManager.Instance.TimerCtrl.GetTime();
        if(this.baseTimerPerLevel > 0)
        {
             levelUp = Mathf.FloorToInt(timer / this.baseTimerPerLevel);
        }
        float totalHp = Mathf.FloorToInt(baseHp * (1f + 0.2f * levelUp));
        this.hp = totalHp;
        //this.maxHp = this.enemyCtrl.ShootableObjectSO.maxHp;
    }
    protected override IEnumerator OnDeadStartCoroutine()
    {
        this.ImpactEnable();
        this.OnDeadDrop();
        yield return StartCoroutine(this.Fading());
        this.Despawn();
    }
    protected virtual void ImpactEnable()
    {
        bool condition = this.IsDead();
        if (!condition) return;
        this.enemyCtrl.EnemyImpact.enabled = false;
    }
    public virtual void OnDeadDrop()
    {
        int typeExp = this.enemyCtrl.ShootableObjectSO.typeOfEXP;
        Vector3 pos = transform.position;
        Quaternion rot = transform.rotation;
        ItemSpawner.Instance.Drop(enemyCtrl.ShootableObjectSO.dropList, pos, rot, typeExp);
    }

    protected virtual void CheckWhichTypeExp(List<ItemDropRate> dropItems)
    {
        foreach (ItemDropRate item in dropItems)
        {
            ItemCode itemCode = item.itemSo.itemCode;
            ItemSo itemSo = item.itemSo as ItemSo;
            if (itemSo == null) continue;
            if (itemCode.ToString() != "ExperienceOrbs") continue;
            List<ExperienceSo> listType = itemSo.listTypes;

        }
    }

    protected virtual void CheckType()
    {

    }
    protected virtual IEnumerator Fading()
    {
        this.enemyCtrl.ObjDeathEffectCtrl.IsDead();
        float time = 0.6f  /*this.enemyCtrl.FadeAway.Duration*/;
        yield return new WaitForSeconds(time);
    }

    protected virtual void Despawn()
    {
        EnemySpawner.Instance.Despawn(transform.parent);
        this.isDead = false;
        this.enemyCtrl.ObjDeathEffectCtrl.FinishEvent();
    }

    //public override void Deduct(float deduct)
    //{
    //    base.Deduct(deduct);
    //    //Debug.LogWarning(transform.name);
    //}
}
