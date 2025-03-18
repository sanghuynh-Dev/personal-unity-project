using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HpText : BaseHp
{
   
    protected virtual void Update()
    {
        this.UpdateTextHp();
    }
   
    protected virtual void UpdateTextHp()
    {
        float hpCurrent = shootableObjectCtrl.DamageReceiver.Hp;
        float hpMax = shootableObjectCtrl.DamageReceiver.MaxHp;

        this.textMeshProUGUI.SetText(hpCurrent + "/" + hpMax);
    }
}
