using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuCanvasCtrl : BaseBehaviour
{
    [SerializeField] protected MenuSettingCtrl menuSettingCtrl;
    public MenuSettingCtrl MenuSettingCtrl => menuSettingCtrl;
    protected bool isMenuActive = false;

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadMenuSettingCtrl();
        this.DisableObj();
    }
    protected virtual void LoadMenuSettingCtrl()
    {
        if (this.menuSettingCtrl != null) return;
        this.menuSettingCtrl = transform.GetComponentInChildren<MenuSettingCtrl>();
        Debug.Log(transform.name + ": LoadMenuSettingCtrl", gameObject);
    }
    protected virtual void DisableObj()
    {
        foreach (Transform child in transform)
        {
            child.gameObject.SetActive(false);
        }
    }
    
    protected override void Start()
    {
        base.Start();
        InputManager.Instance.EscapeEvent += BackMenu;
    }
    protected override void OnDisable()
    {
        base.OnDisable();
        InputManager.Instance.EscapeEvent -= BackMenu;
    }
    protected virtual void BackMenu()
    {
        if (this.menuSettingCtrl.IsOffSetting()) this.menuSettingCtrl.OnOffSetting(true);
        else this.ToggleMenu();
    }
    public void ToggleMenu()
    {
        this.isMenuActive = !this.isMenuActive;
        if (this.isMenuActive) OnEnableMenu();
        else OnDisableMenu();
    }

    protected virtual void OnEnableMenu()
    {
        foreach (Transform child in transform)
        {
            child.gameObject.SetActive(true);
        }
        PauseManager.Instance.PauseGame();
    }
    protected virtual void OnDisableMenu()
    {
        foreach (Transform child in transform)
        {
            child.gameObject.SetActive(false);
        }
        PauseManager.Instance.UnPauseGame();
    }
}
