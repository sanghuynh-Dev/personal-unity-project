using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemDespawn : MonoBehaviourCtrl
{
    [SerializeField] protected ItemSOCtrl itemSOCtrl;
    public ItemSOCtrl ItemSOCtrl => itemSOCtrl;

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadItemSOCtrl();
    }

    protected virtual void LoadItemSOCtrl()
    {
        if (this.itemSOCtrl != null) return;
        this.itemSOCtrl = transform.parent.GetComponent<ItemSOCtrl>();
        Debug.Log(transform.name + ": LoadItemSOCtrl", gameObject);
    }

    public virtual void Despawn()
    {
        ItemSpawner.Instance.Despawn(transform.parent);
        this.itemSOCtrl.ItemSpawnPos.canMove();
    }
}
