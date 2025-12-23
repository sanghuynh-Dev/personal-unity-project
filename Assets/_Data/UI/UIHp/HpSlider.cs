using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HpSlider : BaseHp
{
    [SerializeField] protected Slider slider;
    public Slider Slider => slider;
    public override void OnUpdate()
    {
        base.OnUpdate();
        this.UpdateSliderHp();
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
    protected virtual void UpdateSliderHp()
    {
        float hpCurrent = charCtrl.DamageReceiver.Hp;
        float hpMax = charCtrl.DamageReceiver.MaxHp;

        this.slider.value = Mathf.Lerp(0f, 1f, hpCurrent / hpMax);
    }
}
