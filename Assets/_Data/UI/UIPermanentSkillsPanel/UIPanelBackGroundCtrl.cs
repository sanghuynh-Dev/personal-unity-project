using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIPanelBackGroundCtrl : MonoBehaviourCtrl
{
    [SerializeField] protected RectTransform objBackGround; 
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadObjBackGround();
    }
    protected virtual void LoadObjBackGround()
    {
        if (this.objBackGround != null) return;
        this.objBackGround = (RectTransform)transform.Find("PanelBackground");
        Debug.Log(transform.name + ": LoadObjBackGround", gameObject);
    }

    public virtual void SetActiveBackGround(bool condition)
    {
        this.objBackGround.gameObject.SetActive(condition);
    }
}
