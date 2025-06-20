using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScrollAnimCtrl : MonoBehaviourCtrl
{
    [SerializeField] protected UIScrollMagicCtrl uIScrollMagicCtrl;
    public UIScrollMagicCtrl UIScrollMagicCtrl => uIScrollMagicCtrl;
    [SerializeField] protected RectTransform leftCap;
    [SerializeField] protected RectTransform rightCap;
    [SerializeField] protected RectTransform middle;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadUIScrollMagicCtrl();
        this.LoadMiddle();
        this.LoadLeftCap();
        this.LoadRightCap();
    }
    protected virtual void LoadUIScrollMagicCtrl()
    {
        if (this.uIScrollMagicCtrl != null) return;
        this.uIScrollMagicCtrl = transform.parent.GetComponent<UIScrollMagicCtrl>();
        Debug.Log(transform.name + ": LoadUIScrollMagicCtrl", gameObject);
    }
    protected virtual void LoadLeftCap()
    {
        if (this.leftCap != null) return;
        this.leftCap = (RectTransform)transform.Find("LeftCap");
        Debug.Log(transform.name + ": LoadLeftCap", gameObject);
    }
    protected virtual void LoadRightCap()
    {
        if (this.rightCap != null) return;
        this.rightCap = (RectTransform)transform.Find("RightCap");
        Debug.Log(transform.name + ": LoadRightCap", gameObject);
    }
    protected virtual void LoadMiddle()
    {
        if (this.middle != null) return;
        this.middle = (RectTransform)transform.Find("Middle");
        Debug.Log(transform.name + ": LoadMiddle", gameObject);
    }
}
