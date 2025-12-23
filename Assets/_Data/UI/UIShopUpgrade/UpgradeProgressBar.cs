using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeProgressBar : MonoBehaviourCtrl
{
    [SerializeField] protected Slider slider;
    public Slider Slider => slider;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadSlider();
    }
    protected virtual void LoadSlider()
    {
        if (this.slider != null) return;
        this.slider = transform.GetComponentInChildren<Slider>();
        Debug.Log(transform.name + ": LoadSlider", gameObject);

    }
}
