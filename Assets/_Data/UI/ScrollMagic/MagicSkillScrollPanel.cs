using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MagicSkillScrollPanel : SkillPanelCtrl
{
    [SerializeField] protected PushToPanelScrollMagic pushToPanelScrollMagic;
    public PushToPanelScrollMagic PushToPanelScrollMagic => pushToPanelScrollMagic;
    [SerializeField] protected UIScrollMagicCtrl _UIScrollMagicCtrl;
    public UIScrollMagicCtrl UIScrollMagicCtrl => _UIScrollMagicCtrl;
    [SerializeField] protected CanvasGroup canvasGroup;
    public CanvasGroup CanvasGroup => canvasGroup;

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadCanvasGroup();
        this.LoadUIScrollMagicCtrl();
        this.LoadPushToPanelScrollMagic();
    }
    protected virtual void LoadPushToPanelScrollMagic()
    {
        if (this.pushToPanelScrollMagic != null) return;
        this.pushToPanelScrollMagic = transform.GetComponentInChildren<PushToPanelScrollMagic>();
        Debug.Log(transform.name + ": LoadPushToPanelScrollMagic", gameObject);
    }
    protected virtual void LoadUIScrollMagicCtrl()
    {
        if (this._UIScrollMagicCtrl != null) return;
        this._UIScrollMagicCtrl = transform.parent.GetComponent<UIScrollMagicCtrl>();
        Debug.Log(transform.name + ": LoadUIScrollMagicCtrl", gameObject);
    }
    protected virtual void LoadCanvasGroup()
    {
        if (this.canvasGroup != null) return;
        this.canvasGroup = transform.GetComponent<CanvasGroup>();
        Debug.Log(transform.name + ": LoadCanvasGroup", gameObject);
    }

    public virtual void OpenAndClosePanel(bool condition)
    {
        if (condition) 
        {
            this.pushToPanelScrollMagic.GetListSkills();
            this.canvasGroup.enabled = !condition;
        }
        else this.canvasGroup.enabled = !condition;

    }
   
}
