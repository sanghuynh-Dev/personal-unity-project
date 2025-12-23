using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MagnetCtrl : ItemSOCtrl
{
    [SerializeField] protected MagnetEvent magnetEvent;
    public MagnetEvent MagnetEvent => magnetEvent;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadMagnetEvent();
    }
    protected virtual void LoadMagnetEvent()
    {
        if (this.magnetEvent != null) return;
        this.magnetEvent = transform.GetComponentInChildren<MagnetEvent>();
        Debug.Log(transform.name + ": LoadMagnetEvent", gameObject);
    }
}
