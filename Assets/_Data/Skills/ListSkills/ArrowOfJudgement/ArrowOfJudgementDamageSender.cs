using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrowOfJudgementDamageSender : DamageSender
{
    [SerializeField] protected ArrowOfJudgementCtrl arrowOfJudgementCtrl;
    public ArrowOfJudgementCtrl ArrowOfJudgementCtrl => arrowOfJudgementCtrl;
    public float calculator;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadArrowOfJudgementCtrl();
    }
    protected virtual void LoadArrowOfJudgementCtrl()
    {
        if (this.arrowOfJudgementCtrl != null) return;
        this.arrowOfJudgementCtrl = transform.parent.GetComponent<ArrowOfJudgementCtrl>();
        Debug.Log(transform.name + ": LoadArrowOfJudgementCtrl", gameObject);
    }
    protected override void Send(DamageReceiver damageReceiver)
    {
        float baseDamage = GameManager.Instance.SkillCtrl.ArrowOfJudgement.Damage;
        float damageFromChar = this.arrowOfJudgementCtrl.CharCtrl.DamageCalculation.GetDamage();
        this.calculator = Mathf.FloorToInt(damageFromChar * 0.5f);
        this.damage = baseDamage + calculator;
        damageReceiver.Deduct(this.damage);
        
    }
}
