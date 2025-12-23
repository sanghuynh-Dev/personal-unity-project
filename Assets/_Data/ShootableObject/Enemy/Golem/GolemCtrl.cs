using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GolemCtrl : EnemyCtrl
{
   [Header("Golem Ctrl")]
    [SerializeField] protected SeparateYourself separateYourself;
    public SeparateYourself SeparateYourself => separateYourself;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadSeparateYourself();
    }
    protected virtual void LoadSeparateYourself()
    {
        if (this.separateYourself != null) return;
        this.separateYourself = transform.GetComponentInChildren<SeparateYourself>();
        Debug.Log(transform.name + ": LoadSeparateYourself", gameObject);
    }
}
