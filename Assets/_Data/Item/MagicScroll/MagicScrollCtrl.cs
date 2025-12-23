using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MagicScrollCtrl : ItemSOCtrl
{
    [SerializeField] protected MagicScrollSelectionUI magicScrollSelectionUI;
    public MagicScrollSelectionUI MagicScrollSelectionUI => magicScrollSelectionUI;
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
        this.LoadMagicScrollSelectionUI();
    }
    protected virtual void LoadMagicScrollSelectionUI()
    {
        if (this.magicScrollSelectionUI != null) return;
        this.magicScrollSelectionUI = transform.GetComponentInChildren<MagicScrollSelectionUI>();
        Debug.Log(transform.name + "LoadMagicScrollSelectionUI", gameObject);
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
