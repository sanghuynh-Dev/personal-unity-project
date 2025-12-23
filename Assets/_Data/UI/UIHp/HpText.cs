using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HpText : BaseHp
{
    public override void OnUpdate()
    {
        base.OnUpdate();
        this.UpdateTextHp();
    }
    protected virtual void UpdateTextHp()
    {
        float hpCurrent = charCtrl.DamageReceiver.Hp;
        float hpMax = charCtrl.DamageReceiver.MaxHp;

        this.textMeshProUGUI.SetText(hpCurrent + "/" + hpMax);
    }
}
