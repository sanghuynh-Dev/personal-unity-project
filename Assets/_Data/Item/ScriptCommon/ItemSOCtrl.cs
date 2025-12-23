using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemSOCtrl : MonoBehaviourCtrl
{
    [SerializeField] protected ItemDespawn itemDespawn;
    public ItemDespawn ItemDespawn => itemDespawn;

    [SerializeField] protected ItemSpawnPos itemSpawnPos;
    public ItemSpawnPos ItemSpawnPos => itemSpawnPos;
    [SerializeField] protected BaseSO baseSO;
    public BaseSO BaseSO => baseSO;
    [SerializeField] protected ItemFollowPlayer itemFollowPlayer;
    public ItemFollowPlayer ItemFollowPlayer => itemFollowPlayer;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadBaseSO();
        this.LoadItemDespawn();
        this.LoadItemSpawnPos();
        this.LoadItemFollowPlayer();
        this.HandleComponent(false);
    }
    protected virtual void LoadItemDespawn()
    {
        if (this.itemDespawn != null) return;
        this.itemDespawn = transform.GetComponentInChildren<ItemDespawn>();
        Debug.Log(transform.name + ": LoadItemDespawn", gameObject);
    }
    protected virtual void LoadItemSpawnPos()
    {
        if (this.itemSpawnPos != null) return;
        this.itemSpawnPos = transform.GetComponentInChildren<ItemSpawnPos>();
        Debug.Log(transform.name + ": LoadItemSpawnPos", gameObject);
    }
    protected virtual void LoadBaseSO()
    {
        if (this.baseSO != null) return;
        string resPath = "Item/" + transform.name;
        this.baseSO = Resources.Load<BaseSO>(resPath);
        Debug.Log(transform.name + "LoadBaseSO", gameObject);
    }

    protected virtual void LoadItemFollowPlayer()
    {
        if (this.itemFollowPlayer != null) return;
        this.itemFollowPlayer = transform.GetComponentInChildren<ItemFollowPlayer>();
        Debug.Log(transform.name + ": LoadItemFollowPlayer", gameObject);
    }
    public virtual void HandleComponent(bool condition)
    {
        this.itemFollowPlayer.enabled = condition;
    }
}
