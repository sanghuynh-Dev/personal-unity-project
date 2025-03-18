using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AbstractDeathEffectCtrl : MonoBehaviourCtrl
{
    [SerializeField] protected ObjDeathEffectCtrl objDeathEffectCtrl;
    public ObjDeathEffectCtrl ObjDeathEffectCtrl => objDeathEffectCtrl;

    protected override void LoadComponent()
    {
        base.LoadComponent();
        this.LoadObjDeathEffectCtrl();
    }

    protected virtual void LoadObjDeathEffectCtrl()
    {
        if (this.objDeathEffectCtrl != null) return;
        this.objDeathEffectCtrl = transform.parent.GetComponent<ObjDeathEffectCtrl>();
        Debug.Log(transform.name + ": LoadObjDeathEffectCtrl", gameObject);
    }
}
