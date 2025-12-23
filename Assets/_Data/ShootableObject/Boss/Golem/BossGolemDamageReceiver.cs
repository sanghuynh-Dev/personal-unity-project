using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossGolemDamageReceiver : DamageReceiver
{
    [SerializeField] protected BossCtrl bossCtrl;
    public BossCtrl BossCtrl => bossCtrl;

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadBossCtrl();
    }

    protected virtual void LoadBossCtrl()
    {
        if (this.bossCtrl != null) return;
        this.bossCtrl = transform.parent.GetComponent<BossCtrl>();
        Debug.Log(transform.name + ": LoadBossCtrl", gameObject);
    }
    public override void ReBorn()
    {
        this.isDead = false;
        this.maxHp = this.BossCtrl.ShootableObjectSO.maxHp;
        this.hp = this.maxHp;
    }
    protected override IEnumerator OnDeadStartCoroutine()
    {
        if(this.BossCtrl.GolemSkillManager.phaseCurrent == 1)
        {
            this.bossCtrl.GolemSkillManager.EndSkill();
            CameraSwitcher.Instance.ChangeTarget(10, 20);
            this.bossCtrl.AnimatonManger.CallAnimation("Die");
        }
        else
        {
            PanelRunCompleteCtrl.Instance.OnOffPanel(true);
        }

        yield break;
    }


}
