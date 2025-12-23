using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShowInfoCtrl : SingletonCtrl<ShowInfoCtrl>
{
    [SerializeField] protected ShowText showText;
    public ShowText ShowText => showText;
    [SerializeField] protected ShowModel showModel;
    public ShowModel ShowModel => showModel;
    [SerializeField] protected ButtonUpgradeSo buttonUpgradeSo;
    public ButtonUpgradeSo ButtonUpgradeSo => buttonUpgradeSo;


    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadShowText();
        this.LoadShowModel();
    }
    protected virtual void LoadShowText()
    {
        if (this.showText != null) return;
        this.showText = transform.GetComponentInChildren<ShowText>();
        Debug.Log(transform.name + ": LoadShowText", gameObject);
    }
    protected virtual void LoadShowModel()
    {
        if (this.showModel != null) return;
        this.showModel = transform.GetComponentInChildren<ShowModel>();
        Debug.Log(transform.name + ": LoadShowModel", gameObject);
    }
    public virtual void SetButtonUpgradeSo(ButtonUpgradeSo buttonUpgradeSo)
    {
        this.buttonUpgradeSo = buttonUpgradeSo;
        this.showModel.ChangeModel(buttonUpgradeSo.icon);
        this.showText.SetTexts(buttonUpgradeSo);
    }
}
