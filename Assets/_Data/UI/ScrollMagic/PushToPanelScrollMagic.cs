using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PushToPanelScrollMagic : PushToPanel
{
    [SerializeField] protected MagicSkillScrollModel magicSkillScrollModel;
    public MagicSkillScrollModel MagicSkillScrollModel => magicSkillScrollModel;
    [SerializeField] protected MagicSkillScrollPanel magicSkillScrollPanel;
    public MagicSkillScrollPanel MagicSkillScrollPanel => magicSkillScrollPanel;
    //public Transform magicScroll;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadMagicSkillScrollPanel();
        this.LoadMagicSkillScrollModel();
    }
    protected virtual void LoadMagicSkillScrollModel()
    {
        if (this.magicSkillScrollModel != null) return;
        this.magicSkillScrollModel = transform.GetComponentInChildren<MagicSkillScrollModel>();
        Debug.Log(transform.name + ": LoadMagicSkillScrollModel", gameObject);
    }
    protected virtual void LoadMagicSkillScrollPanel()
    {
        if (this.magicSkillScrollPanel != null) return;
        this.magicSkillScrollPanel = transform.parent.GetComponent<MagicSkillScrollPanel>();
        Debug.Log(transform.name + ": LoadMagicSkillScrollPanel", gameObject);
    }

    //public virtual void GetItemToDespawn(Transform obj)
    //{
    //    this.magicScroll = obj;
    //}
    // public virtual void DespawnObj()
    //{
    //    MagicScrollCtrl magicScrollCtrl = this.magicScroll.GetComponent<MagicScrollCtrl>();
    //    if (magicScroll == null) return;
    //    magicScrollCtrl.ItemDespawn.Despawn();
    //    this.magicScroll = null;
    //}
}
