using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpeedPotionIcon : MonoBehaviourCtrl
{
    [SerializeField] protected IconDespawn iconDespawn;
    public IconDespawn IconDespawn => iconDespawn;
    [SerializeField] protected IconCount iconCount;
    public IconCount IconCount => iconCount;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadIconDespawn();
        this.LoadIconCount();
    }


    protected virtual void LoadIconDespawn()
    {
        if (this.iconDespawn != null) return;
        this.iconDespawn = transform.GetComponentInChildren<IconDespawn>();
        Debug.Log(transform.name + ": LoadIconDespawn", gameObject);
    }
    protected virtual void LoadIconCount()
    {
        if (this.iconCount != null) return;
        this.iconCount = transform.GetComponentInChildren<IconCount>();
        Debug.Log(transform.name + ": LoadIconCount", gameObject);
    }
}
