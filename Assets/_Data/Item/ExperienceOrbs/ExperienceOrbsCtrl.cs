using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExperienceOrbsCtrl : MonoBehaviourCtrl
{
    [SerializeField] protected ItemSo itemSo;
    public ItemSo ItemSo => itemSo;

    protected override void LoadComponent()
    {
        base.LoadComponent();
        this.LoadItemSo();
    }

    protected virtual void LoadItemSo()
    {
        if (this.itemSo != null) return;
        string resPath = "Item/" + transform.name;
        this.itemSo = Resources.Load<ItemSo>(resPath);
        Debug.Log(transform.name + "LoadItemSo", gameObject);
    }
}
