using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public abstract class SliderCtrl : MonoBehaviourCtrl
{
    [SerializeField] protected Slider slider;
    public Slider Slider => slider;
    protected override void Start()
    {
        base.Start();
        this.AddOnChangeValue();
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadSlider();
    }
    protected virtual void LoadSlider()
    {
        if (this.slider != null) return;
        this.slider = transform.GetComponent<Slider>();
        Debug.Log(transform.name + ": LoadSlider", gameObject);
    }
    protected virtual void AddOnChangeValue()
    {
        this.slider.onValueChanged.AddListener(this.ChangeValue);
    }
    protected abstract void ChangeValue(float value);
   
}
