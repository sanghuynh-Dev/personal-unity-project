using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IconDespawn : MonoBehaviour
{
    public virtual void Despawn()
    {
        IconSpawner.Instance.Despawn(transform.parent);
    }
}
