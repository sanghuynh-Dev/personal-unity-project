using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrailCtrlAbstract : MonoBehaviourCtrl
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
}
