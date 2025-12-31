using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIPointKillEnemy : BaseTMProAndUpdate
{
    public override void OnUpdate()
    {
        base.OnUpdate();
        this.UpdateTextKill();
    }
    protected virtual void UpdateTextKill()
    {
        int kills = GameManager.Instance.PointKillEnemy.Kills;

        this.textMeshProUGUI.SetText(kills.ToString());
    }
}
