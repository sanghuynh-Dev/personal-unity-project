using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIButtonKey : MonoBehaviourCtrl
{
    [SerializeField] protected CtrlHotKey ctrlHotKey;
    public CtrlHotKey CtrlHotKey => ctrlHotKey;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadCtrlHotKey();
    }
    protected virtual void LoadCtrlHotKey()
    {
        if (this.ctrlHotKey != null) return;
        this.ctrlHotKey = transform.parent.GetComponent<CtrlHotKey>();
        Debug.Log(transform.name + "LoadCtrlHotKey", gameObject);
    }
}
