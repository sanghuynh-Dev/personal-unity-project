using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ListTarget : MonoBehaviourCtrl
{
    [SerializeField] protected List<Transform> listTargets;
    [SerializeField] protected BoxCollider boxCollider;
    [SerializeField] protected int limitObj;
         
    protected override void Start()
    {
        base.Start();
        InvokeRepeating(nameof(ResetListTarget), 0f, 2f);
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadBoxCollider();
    }
    protected virtual void LoadBoxCollider()
    {
        if (this.boxCollider != null) return;
        this.boxCollider = transform.GetComponent<BoxCollider>();
        Debug.Log(transform.name + ": LoadBoxCollider", gameObject);
    }
    protected virtual void OnTriggerEnter(Collider other)
    {
        this.AddTarget(other.transform);
    }

    protected virtual void AddTarget(Transform prefab)
    {
        if (this.listTargets.Count >= this.limitObj) return;
        EnemyDamageSender enemyDamageSender = prefab.GetComponent<EnemyDamageSender>();
        if (enemyDamageSender == null) return;
        this.listTargets.Add(prefab);
    }
    public virtual void ResetListTarget()
    {
        this.listTargets.Clear();
        this.boxCollider.enabled = false;
        this.boxCollider.enabled = true;
    }

    public virtual Transform GetTarget()
    {
        if (this.listTargets.Count <= 0) return null;
        int value = Random.Range(0,2);
        return this.listTargets[value];
    }
}
