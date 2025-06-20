using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlipTrail : FlipObj
{
    [SerializeField] protected TrailCtrl trailCtrl;
    public TrailCtrl TrailCtrl => trailCtrl;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadTrailCtrl();
    }
    protected virtual void LoadTrailCtrl()
    {
        if (this.trailCtrl != null) return;
        this.trailCtrl = transform.parent.GetComponent<TrailCtrl>();
        Debug.Log(transform.name + ": LoadTrailCtrl", gameObject);
    }
    protected override void Flip()
    {
        float angle = this.trailCtrl.ObjLookAtPLayer.AngleNumber;
        if (angle < 90 || angle > -90) this.spriteRenderer.flipX = true; 
        if (angle > 90 || angle < -90) this.spriteRenderer.flipX = false; 
    }
}
