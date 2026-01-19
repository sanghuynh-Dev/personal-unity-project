using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MagicBookDespawn : DespawnByTime
{
    //[SerializeField] protected SkillsCtrl skillsCtrl;
    //public SkillsCtrl SkillsCtrl => skillsCtrl;
    //protected override void LoadComponents()
    //{
    //    base.LoadComponents();
    //    this.LoadMagicBookCtrl();
    //}
    //protected virtual void LoadMagicBookCtrl()
    //{
    //    if (this.skillsCtrl != null) return;
    //    this.skillsCtrl = transform.parent.GetComponent<SkillsCtrl>();
    //    Debug.Log(transform.name + ": LoadMagicBookCtrl", gameObject);
    //}
    public override void DespawnObj()
    {
        this.GiveBack();
        SkillSpawner.Instance.Despawn(transform.parent);
    }

    protected virtual void GiveBack()
    {
        GameManager.Instance.SkillCtrl.MagicBook.SetConditionMagicBook(true);
    }
}
