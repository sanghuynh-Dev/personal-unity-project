using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MagnetDespawn : MonoBehaviourCtrl
{
    [SerializeField] protected MagnetCtrl magnetCtrl;
    public MagnetCtrl MagnetCtrl => magnetCtrl;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadMagnetCtrl();
    }
    protected virtual void LoadMagnetCtrl()
    {
        if (this.magnetCtrl != null) return;
        this.magnetCtrl = transform.parent.GetComponent<MagnetCtrl>();
        Debug.Log(transform.name + ": LoadMagnetCtrl", gameObject);
    }
    public virtual void Despawn()
    {
        ItemSpawner.Instance.Despawn(transform.parent);
        this.magnetCtrl.ItemSpawnPos.canMove();
    }
}
