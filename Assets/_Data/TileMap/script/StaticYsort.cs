using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class StaticYsort : MonoBehaviourCtrl
{
    [SerializeField] protected List<Ysort> listYsort = new();
    protected override void OnEnable()
    {
        foreach (Ysort sr in this.listYsort)
        {
            sr.ResetSortingOrder();
            sr.Sorting(transform.position);
        }
    }

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadYsorts();
    }

    protected virtual void LoadYsorts()
    {
        Ysort[] ysort = GetComponentsInChildren<Ysort>();
        this.listYsort = ysort.ToList();
    }
}
