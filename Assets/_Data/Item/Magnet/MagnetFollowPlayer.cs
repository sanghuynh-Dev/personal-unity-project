using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MagnetFollowPlayer : ItemFollowPlayer
{
    [SerializeField] protected MagnetCtrl magnetCtrl;
    public MagnetCtrl MagnetCtrl => magnetCtrl;
    protected override void OnEnable()
    {
        base.OnEnable();
        this.alreadyAdded = false;
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadMagnetCtrl();
    }
    protected virtual void LoadMagnetCtrl()
    {
        if (this.magnetCtrl != null) return;
        this.magnetCtrl = transform.parent.GetComponent<MagnetCtrl>();
        Debug.Log(transform.name + ": LoadMagnetCtrl", gameObject);
    }
    protected override void Event()
    {
        this.magnetCtrl.MagnetEvent.CollectItems();
    }
}
