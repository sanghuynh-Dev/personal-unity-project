using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseHp : BaseTMProAndUpdate
{
    [SerializeField] protected CharCtrl charCtrl;
    public CharCtrl CharCtrl => charCtrl;

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadShootableObjectCtrl();
    }
    protected virtual void LoadShootableObjectCtrl()
    {
        if (this.charCtrl != null) return;
        this.charCtrl = GameObject.Find("PlayerHolder").GetComponentInChildren<CharCtrl>();
        Debug.Log(transform.name + ": LoadShootableObjectCtrl", gameObject);
    }
    
}
