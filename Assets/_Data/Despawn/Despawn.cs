using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Despawn : MonoBehaviourCtrl
{

    protected virtual void Update()
    {
        this.Despawning();
    }
    protected virtual void Despawning()
    {
        if (!this.CanDespawnObj()) return;
        this.DespawnObj();
    }
   
    public virtual void DespawnObj() { }
   

    protected abstract bool CanDespawnObj();
}
