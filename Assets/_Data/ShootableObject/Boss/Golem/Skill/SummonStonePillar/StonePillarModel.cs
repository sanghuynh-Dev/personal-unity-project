using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StonePillarModel : MonoBehaviour
{
    protected virtual void Despawn()
    {
        SkillSpawner.Instance.Despawn(transform.parent);
    }
}
