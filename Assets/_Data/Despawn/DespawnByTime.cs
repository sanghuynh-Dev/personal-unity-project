using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DespawnByTime : Despawn
{
    [SerializeField] protected float time = 0f;
    [SerializeField] protected float limitTime;

    protected override void OnEnable()
    {
        base.OnEnable();
        this.time = 0f;
    }
    protected override void Update()
    {
        base.Update();
        this.TimeLife();
    }
    protected override bool CanDespawnObj()
    {
        if (this.time >= this.limitTime) return true;
        return false;
    }

    protected virtual void TimeLife()
    {
        if (this.time >= this.limitTime) return;
        this.time += Time.deltaTime;
    }
}
