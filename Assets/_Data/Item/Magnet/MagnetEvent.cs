using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MagnetEvent : MonoBehaviourCtrl
{
    [SerializeField] protected MagnetCtrl magnetCtrl;
    public MagnetCtrl MagnetCtrl => magnetCtrl;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadMagnetCtrl();
    }
    protected virtual void LoadMagnetCtrl()
    {
        if (this.magnetCtrl != null) return;
        this.magnetCtrl = transform.parent.GetComponent<MagnetCtrl>();
        Debug.Log(transform.name + ": LoadMagnetCtrl", gameObject);
    }
    public virtual void CollectItems()
    {
        Transform holder = ItemSpawner.Instance.Holder;
        foreach(Transform child in holder)
        {
            if (child.name == "MagicScroll") continue;
            if (child.gameObject.activeSelf == false) continue;
            child.GetComponent<ItemSOCtrl>().HandleComponent(true);
        }
        this.magnetCtrl.HandleComponent(false);
        this.magnetCtrl.ItemDespawn.Despawn();
    }
}
