using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EXPBar : MonoBehaviourCtrl
{
    [SerializeField] protected Slider slider;
    public Slider Slider => slider;
    [SerializeField] protected Slider easeSlider;
    [SerializeField] protected float speed = 0.05f;

    protected virtual void Update()
    {
        this.UpdateEXPBar();
        this.AnimBarEXP();
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadSlider();
        this.LoadEaseSlider();
    }
    protected virtual void LoadSlider()
    {
        if (this.slider != null) return;
        this.slider = transform.GetComponent<Slider>();
        Debug.Log(transform.name + ": LoadSlider", gameObject);
    }
    protected virtual void LoadEaseSlider()
    {
        if (this.easeSlider != null) return;
        this.easeSlider = transform.Find("EaseExperienceBar").GetComponent<Slider>();
        Debug.Log(transform.name + ": LoadEaseSlider", gameObject);
    }


    protected virtual void AnimBarEXP()
    {
        float EXP = GameManager.Instance.Level.ExperienceCurrent;
        if (this.easeSlider.value == this.slider.value) return;
        this.slider.value = Mathf.Lerp(this.slider.value, this.easeSlider.value, this.speed);
    }
    protected virtual void UpdateEXPBar()
    {
        float EXPCurrent = GameManager.Instance.Level.ExperienceCurrent;
        float EXPMax = GameManager.Instance.Level.ExperienceToLevelup;

        this.easeSlider.value = Mathf.Lerp(0f, 1f, EXPCurrent / EXPMax);
    }
}
