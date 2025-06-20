using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MagicScrollDespawn : MonoBehaviourCtrl
{
    public virtual void Despawn()
    {
        ItemSpawner.Instance.Despawn(transform.parent);
    }
}
