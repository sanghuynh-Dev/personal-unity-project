using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Despawn : MonoBehaviourCtrl
{

    protected virtual void FixedUpdate()
    {
        this.Despawning();
    }
    protected virtual void Despawning()
    {
        if (!this.CanDespawnObj()) return;
        this.DespawnObj();
    }
   
    public virtual void DespawnObj()
    {
        Destroy(transform.gameObject);
    }

    protected abstract bool CanDespawnObj();
}
