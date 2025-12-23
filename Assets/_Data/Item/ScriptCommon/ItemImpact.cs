using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemImpact : MonoBehaviourCtrl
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
        Debug.Log(transform.name + "LoadItemSOCtrl", gameObject);
    }
    protected void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;
        this.itemSOCtrl.HandleComponent(true);
        this.FilterObj();
    }
    protected virtual void FilterObj()
    {
        MagicScrollCtrl magicScrollCtrl = transform.parent.GetComponent<MagicScrollCtrl>();
        if (magicScrollCtrl == null) return;
        UIScrollMagicCtrl.Instance.MagicSkillScrollPanel.GetItemToDespawn(transform.parent);
    }
}
