using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IndicatorArrowCtrlAbstract : MonoBehaviourCtrl
{
    [SerializeField] protected IndicatorArrowCtrl indicatorArrowCtrl;
    public IndicatorArrowCtrl IndicatorArrowCtrl => indicatorArrowCtrl;

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadIndicatorArrowCtrl();
    }
    protected virtual void LoadIndicatorArrowCtrl()
    {
        if (this.indicatorArrowCtrl != null) return;
        this.indicatorArrowCtrl = transform.GetComponent<IndicatorArrowCtrl>();
        Debug.Log(transform.name + ": LoadIndicatorArrowCtrl", gameObject);
    }
}
