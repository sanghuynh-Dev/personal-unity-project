using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuSettingCtrl : MonoBehaviourCtrl
{
    [SerializeField] protected MenuCanvasCtrl menuCanvasCtrl;
    public MenuCanvasCtrl MenuCanvasCtrl => menuCanvasCtrl;

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadMenuCanvasCtrl();
    }
    protected virtual void LoadMenuCanvasCtrl()
    {
        if (this.menuCanvasCtrl != null) return;
        this.menuCanvasCtrl = transform.parent.GetComponent<MenuCanvasCtrl>();
        Debug.Log(transform.name + ": LoadMenuCanvasCtrl", gameObject);
    }

    public virtual void OnOffSetting(bool condition)
    {
        foreach(Transform child in transform)
        {
            if(child.name != "Setting")
            {
                child.gameObject.SetActive(condition);
                continue;
            }
            child.gameObject.SetActive(!condition);
        }
    }

    public virtual bool IsOffSetting()
    {
        foreach (Transform child in transform)
        {
            if (child.name == "Setting")
            {
                return child.gameObject.activeSelf;
            }
        }
        return false;
    }
    
}
