using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonSetting : OnClickButtons
{
    [SerializeField] protected MenuSettingCtrl menuSettingCtrl;
    public MenuSettingCtrl MenuSettingCtrl => menuSettingCtrl;
    
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadMenuSettingCtrl();
    }
    protected virtual void LoadMenuSettingCtrl()
    {
        if (this.menuSettingCtrl != null) return;
        this.menuSettingCtrl = transform.parent.parent.GetComponent<MenuSettingCtrl>();
        Debug.Log(transform.name + ": LoadMenuSettingCtrl", gameObject);
    }
  
    protected override void Onclick()
    {
        base.Onclick();
        this.menuSettingCtrl.OnOffSetting(false);
    }
}
