using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterImpact : MonoBehaviourCtrl
{
    [SerializeField] protected MonsterEyeCtrl monsterEyeCtrl;
    public MonsterEyeCtrl MonsterEyeCtrl => monsterEyeCtrl;
    [SerializeField] protected SphereCollider sphereCollider;
    public SphereCollider SphereCollider => sphereCollider;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadMonsterEyeCtrl();
        this.LoadCapsuleCollider();
    }
    protected virtual void LoadMonsterEyeCtrl()
    {
        if (this.monsterEyeCtrl != null) return;
        this.monsterEyeCtrl = transform.parent.GetComponent<MonsterEyeCtrl>();
        Debug.Log(transform.name + ": LoadMonsterEyeCtrl", gameObject);
    }
    protected virtual void LoadCapsuleCollider()
    {
        if (this.sphereCollider != null) return;
        this.sphereCollider = transform.GetComponent<SphereCollider>();
        this.sphereCollider.isTrigger = true;
        Debug.Log(transform.name + ": LoadCapsuleCollider", gameObject);
    }
    public virtual void SetActiveCollider()
    {
        this.sphereCollider.enabled = false;
        this.sphereCollider.enabled = true;
    }
    private void OnTriggerEnter(Collider other)
    {
        Debug.LogWarning("Error");
        this.MonsterEyeCtrl.MonsterEyeDamageSender.Send(other.transform.parent);
    }
}
