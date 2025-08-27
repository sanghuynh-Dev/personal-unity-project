using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CalculateDamage : MonoBehaviourCtrl
{
    [SerializeField] protected float damageFromUpGradeIndexBasic = 0f;
    [SerializeField] protected float damageFromChar;
    [SerializeField] protected CharCtrl charCtrl;
    public CharCtrl CharCtrl => charCtrl;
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
    public virtual float _CalculateDamage()
    {
        //this.damageFromChar = this.GetDamageFromChar();
        //float damageCurrent = this.damageFromChar + this.damageFromUpGradeIndexBasic;
        return this.damageFromUpGradeIndexBasic;
    }
    //protected virtual float GetDamageFromChar()
    //{
    //    return this.charCtrl.CharacterDataSO.damage;
    //}
    public virtual void GetDamageFromUpGradeIndexBasic(float damageBonus)
    {
        this.damageFromUpGradeIndexBasic += damageBonus;
    }

    public virtual float GetDamage()
    {
        return this.damageFromUpGradeIndexBasic;
    }
}
