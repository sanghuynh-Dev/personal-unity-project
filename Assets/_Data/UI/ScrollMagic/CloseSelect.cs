using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CloseSelect : OnClickButtons
{
    [SerializeField] protected UIScrollMagicCtrl _UIScrollMagicCtrl;
    public UIScrollMagicCtrl UIScrollMagicCtrl => _UIScrollMagicCtrl;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadUIScrollMagicCtrl();
    }
    protected virtual void LoadUIScrollMagicCtrl()
    {
        if (this._UIScrollMagicCtrl != null) return;
        this._UIScrollMagicCtrl = transform.parent.GetComponent<UIScrollMagicCtrl>();
        Debug.Log(transform.name + ": LoadUIScrollMagicCtrl", gameObject);
    }
    protected override void Onclick()
    {
        base.Onclick();
        this._UIScrollMagicCtrl.DisableChild();
    }
}
