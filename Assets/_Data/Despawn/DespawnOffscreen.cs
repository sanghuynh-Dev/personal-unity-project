using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DespawnOffscreen : Despawn
{
    [SerializeField] protected BossIndicator bossIndicator;
    public BossIndicator BossIndicator => bossIndicator;

    protected override void LoadComponent()
    {
        base.LoadComponent();
        this.LoadBossIndicator();
    }
    protected virtual void LoadBossIndicator()
    {
        if (this.bossIndicator != null) return;
        this.bossIndicator = transform.parent.GetComponent<BossIndicator>();
        Debug.Log(transform.name + ": LoadBossIndicator", gameObject);
    }
    protected override bool CanDespawnObj()
    {
        bool isOffscreen = this.bossIndicator.IndicatorArrowCtrl.SpawnIndicator.IsOutsideCamera(this.bossIndicator.itemPos);
        return !isOffscreen;
    }

    public override void DespawnObj()
    {
        this.bossIndicator.IndicatorArrowCtrl.SpawnIndicator.DeductArrowNumber(1);
        IndicatorArrowSpawner.Instance.Despawn(transform.parent);
    }
}
