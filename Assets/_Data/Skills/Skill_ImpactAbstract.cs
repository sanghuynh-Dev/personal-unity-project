using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public abstract class Skill_ImpactAbstract : MonoBehaviourCtrl
{
    [SerializeField] protected MagicBookCtrl magicBookCtrl;
    public MagicBookCtrl MagicBookCtrl => magicBookCtrl;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadMagicBookCtrl();
    }
    protected virtual void LoadMagicBookCtrl()
    {
        if (this.magicBookCtrl != null) return;
        this.magicBookCtrl = transform.parent.GetComponent<MagicBookCtrl>();
        Debug.Log(transform.name + ": LoadMagicBookCtrl", gameObject);
    }
}
