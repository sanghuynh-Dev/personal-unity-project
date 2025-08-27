using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CharacterStats : MonoBehaviourCtrl
{
    [SerializeField] protected Slider slider;
    [SerializeField] protected TextMeshProUGUI textMeshProUGUI;

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadSlider();
        this.LoadTextMeshProUGUI();
    }
    protected virtual void LoadSlider()
    {
        if (this.slider != null) return;
        this.slider = transform.Find("Bar").GetComponent<Slider>();
        this.slider.maxValue = 1.5f;
    }
    protected virtual void LoadTextMeshProUGUI()
    {
        if (this.textMeshProUGUI != null) return;
        this.textMeshProUGUI = transform.Find("Number").GetComponent<TextMeshProUGUI>();
    }

    public virtual void UpdateStats(float stats)
    {
        this.slider.value = stats / 100f;
        this.textMeshProUGUI.text = (stats / 100f).ToString();
    }
}
