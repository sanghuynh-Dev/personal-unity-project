using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CalculateDamage : MonoBehaviourCtrl
{
    [SerializeField] protected float damageFromUpGradeIndexBasic = 0f;
    [SerializeField] protected float damageBonusFromShopUpGrade = 0f;
    [SerializeField] protected float damageFromChar;
    [SerializeField] protected CharCtrl charCtrl;
    public CharCtrl CharCtrl => charCtrl;
    protected override void Start()
    {
        base.Start();
        this.SetDamageWhenStart();
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadCharCtrl();
    }
    protected virtual void LoadCharCtrl()
    {
        if (this.charCtrl != null) return;
        this.charCtrl = transform.parent.GetComponent<CharCtrl>();
        Debug.Log(transform.name + ": LoadCharCtrl", gameObject);
    }

    protected virtual void SetDamageWhenStart()
    {
        int level = ShopUpgradeManagerInRun.Instance.GetLevel("ATK");

        this.damageFromChar = this.charCtrl.CharacterDataSO.damage;
        float bonus = Mathf.Round((this.damageFromChar * (level * 0.1f)) * 10f) / 10f;
        this.damageBonusFromShopUpGrade = Mathf.Round(bonus);
    }
    public virtual float _CalculateDamage()
    {
        float totalDamage = this.damageFromChar + this.damageBonusFromShopUpGrade + this.damageFromUpGradeIndexBasic;
        return totalDamage;
    }
    public virtual void GetDamageFromUpGradeIndexBasic(float damageBonus)
    {
        this.damageFromUpGradeIndexBasic += damageBonus;
    }

    public virtual float GetDamage()
    {
        return this.damageFromUpGradeIndexBasic;
    }
}
