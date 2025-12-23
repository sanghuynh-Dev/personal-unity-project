using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExplosionEventAnimationCtrl : MonoBehaviourCtrl
{
    [SerializeField] protected Animator animator;
    public Animator Animator => animator;
    [SerializeField] protected RandomEventCtrl randomEventCtrl;
    public RandomEventCtrl RandomEventCtrl => randomEventCtrl;

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadRandomEventCtrl();
        this.LoadAnimator();
    }

    protected virtual void LoadRandomEventCtrl()
    {
        if (this.randomEventCtrl != null) return;
        this.randomEventCtrl = transform.parent.parent.GetComponent<RandomEventCtrl>();
        Debug.Log(transform.name + ": LoadRandomEventCtrl", gameObject);
    }
    protected virtual void LoadAnimator()
    {
        if (this.animator != null) return;
        this.animator = transform.GetComponent<Animator>();
        Debug.Log(transform.name + ": LoadAnimator", gameObject);
    }

    protected virtual void Despawn()
    {
        RandomEventSpawner.Instance.Despawn(transform.parent);
    }
}
