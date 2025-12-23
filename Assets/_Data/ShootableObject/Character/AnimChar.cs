using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimChar : MonoBehaviourCtrl
{
    [SerializeField] protected Animator animator;

    protected virtual void FixedUpdate()
    {
        this.SwapAnim();
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadAnimator();
    }
    protected virtual void LoadAnimator()
    {
        if (this.animator != null) return;
        this.animator = transform.GetComponent<Animator>();
        Debug.Log(transform.name + ": LoadAnimator", gameObject);
    }

    protected virtual void SwapAnim()
    {
        Vector3 vector = InputManager.Instance.Vector;
        this.animator.SetFloat("Move", Mathf.Abs(vector.magnitude));
    }


}
