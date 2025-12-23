using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonResume : OnClickButtons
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
        this.menuSettingCtrl.MenuCanvasCtrl.ToggleMenu();
        EventSystem.current.SetSelectedGameObject(null);
    }
}
