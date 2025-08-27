using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamagePopupDespawn : MonoBehaviour
{
    public virtual void DespawnObj()
    {
        DamagePopupSpawner.Instance.Despawn(transform.parent);
    }
}
