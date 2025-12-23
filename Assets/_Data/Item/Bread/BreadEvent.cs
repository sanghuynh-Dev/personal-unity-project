using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BreadEvent : MonoBehaviourCtrl
{
    [SerializeField] protected BreadCtrl breadCtrl;
    public BreadCtrl BreadCtrl => breadCtrl;
    [SerializeField] protected float amountOfHealthRecovered;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadBreadCtrl();
    }
    protected virtual void LoadBreadCtrl()
    {
        if (this.breadCtrl != null) return;
        this.breadCtrl = transform.parent.GetComponent<BreadCtrl>();
        Debug.Log(transform.name + ": LoadBreadCtrl", gameObject);
    }
    public virtual void Heal()
    {
        CharCtrl charCtrl = PlayerHolder.Instance.GetObj().GetComponent<CharCtrl>();
        charCtrl.DamageReceiver.Heal(this.amountOfHealthRecovered);
        this.breadCtrl.HandleComponent(false);
        this.breadCtrl.ItemDespawn.Despawn();
    }
}
