using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpgradeIndexBasic : UpgradeButtonBase
{
    [SerializeField] protected float addHealth = 5f;
    [SerializeField] protected float addSpeedMove = 0.2f;
    [SerializeField] protected float addPickUpZone = 0.05f;
    [SerializeField] protected float addDamage = 3f;
    [SerializeField] protected int addCoin = 300;
    [SerializeField] protected float heal = 20f;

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
            case "AddCoin":
                this.SetDamage();
                break;
            case "RecoverHP":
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
        CharCtrl.Instance.CalculateDamage.GetDamageFromUpGradeIndexBasic(this.addDamage);
        this.uIButtonKey.CtrlHotKey.FinishEvent();
    }
    protected virtual void AddCoin()
    {
        GameManager.Instance.CoinManager.AddCoins(this.addCoin);
        this.uIButtonKey.CtrlHotKey.FinishEvent();
    }
    protected virtual void RecoverHP()
    {
        CharCtrl charCtrl = PlayerHolder.Instance.GetObj().GetComponent<CharCtrl>();
        charCtrl.DamageReceiver.Heal(this.heal);
        this.uIButtonKey.CtrlHotKey.FinishEvent();
    }

    protected override void Onclick()
    {
        this.SelectionIndex();
    }
}
