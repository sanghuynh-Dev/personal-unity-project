using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlashDespawn : MonoBehaviour
{
    public virtual void DespawnObj()
    {
        SlashSpawner.Instance.Despawn(transform.parent);
    }
}
