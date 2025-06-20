using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseHp : BaseTMPro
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
        Transform holder = GameObject.Find("PlayerHolder")?.transform;
        this.charCtrl = holder?.Find("SwordsMan").GetComponent<CharCtrl>();
        Debug.Log(transform.name + ": LoadShootableObjectCtrl", gameObject);
    }
    
}
