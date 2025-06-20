using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MagicScrollCtrl : ItemSOCtrl
{
    [SerializeField] protected MagicScrollDespawn magicScrollDespawn;
    public MagicScrollDespawn MagicScrollDespawn => magicScrollDespawn;
    protected override void OnEnable()
    {
        base.OnEnable();
        this.RemoveAndAddItem(true);
    }
    protected override void OnDisable()
    {
        base.OnDisable();
        this.RemoveAndAddItem(false);
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadMagicScrollDespawn();
    }
    protected virtual void LoadMagicScrollDespawn()
    {
        if (this.magicScrollDespawn != null) return;
        this.magicScrollDespawn = transform.GetComponentInChildren<MagicScrollDespawn>();
        Debug.Log(transform.name + "LoadMagicScrollDespawn", gameObject);
    }
    protected virtual void RemoveAndAddItem(bool condition)
    {
        if (condition)
        {
            ItemSpawner.Instance.AddItemSo(this.transform);
        }
        else
        {
            ItemSpawner.Instance.RemoveItemSo(this.transform);
        }
    }
}
