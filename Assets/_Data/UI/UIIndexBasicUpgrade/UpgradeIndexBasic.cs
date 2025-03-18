using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpgradeIndexBasic : UpgradeButtonBase
{
    [SerializeField] protected float addHealth = 5f;
    [SerializeField] protected float addSpeedMove = 0.2f;
    [SerializeField] protected float addPickUpZone = 0.05f;
    [SerializeField] protected float addDamage = 3f;

    protected override void OnClick()
    {
        this.SelectionIndex();
    }
    protected virtual void SelectionIndex()
    {
        string nameIndex = transform.name;
        Debug.Log(nameIndex);
        switch (nameIndex)
        {
            case "IncreaseHealth":
                this.SetHealth();
                break;
            case "IncreaseMoveSpeed":
                this.SetSpeedMove();
                break;
            case "IncreasePickUpZone":
                this.SetPickUpZone();
                break;
            case "IncreaseDamage":
                this.SetDamage();
                break;
        }
    }
    protected virtual void SetHealth()
    {
        CharCtrl.Instance.DamageReceiver.AddHp(this.addHealth);
        this.uIButtonKey.CtrlHotKey.FinishEvent(); 
    }
    protected virtual void SetSpeedMove()
    {
        CharCtrl.Instance.CharMovement.IncreaseSpeed(this.addSpeedMove);
        this.uIButtonKey.CtrlHotKey.FinishEvent();
    }
    protected virtual void SetPickUpZone()
    {
        CharCtrl.Instance.Pickup.IncreasePickUpZone(this.addPickUpZone);
        this.uIButtonKey.CtrlHotKey.FinishEvent();
    }
    protected virtual void SetDamage()
    {
        CharCtrl.Instance.DamageCalculation.GetDamageFromUpGradeIndexBasic(this.addDamage);
        this.uIButtonKey.CtrlHotKey.FinishEvent();
    }
}
