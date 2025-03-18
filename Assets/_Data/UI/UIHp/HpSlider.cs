using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HpSlider : BaseHp
{
    [SerializeField] protected Slider slider;
    public Slider Slider => slider;
    protected virtual void Update()
    {
        this.UpdateSliderHp();
    }
    protected override void LoadComponent()
    {
        base.LoadComponent();
        this.LoadSlider();
    }
    protected virtual void LoadSlider()
    {
        if (this.slider != null) return;
        this.slider = transform.GetComponent<Slider>();
        Debug.Log(transform.name + ": LoadSlider", gameObject);
    }
    protected virtual void UpdateSliderHp()
    {
        float hpCurrent = shootableObjectCtrl.DamageReceiver.Hp;
        float hpMax = shootableObjectCtrl.DamageReceiver.MaxHp;

        this.slider.value = Mathf.Lerp(0f, 1f, hpCurrent / hpMax);
    }
}
