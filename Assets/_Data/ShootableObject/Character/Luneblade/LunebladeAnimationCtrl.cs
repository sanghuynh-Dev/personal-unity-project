using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LunebladeAnimationCtrl : AnimChar
{
    private int comboStep = 0;
    private float lastAttackTime = 0f;
    private float comboDelay = 0.4f;
    //protected override void OnEnable()
    //{
    //    base.OnEnable();
    //    InputManager.Instance.OnAttack += OnAttack;
    //}
    //protected override void OnDisable()
    //{
    //    base.OnDisable();
    //    InputManager.Instance.OnAttack -= OnAttack;
    //}

    protected void OnAttack()
    {
        if (Time.time - lastAttackTime > comboDelay)
        {
            // reset combo if wait too long
            comboStep = 0;
        }
        comboStep++;
        lastAttackTime = Time.time;
        if (comboStep == 1)
        {
            animator.SetTrigger("Attack1");
        }
        else if (comboStep == 2)
        {
            animator.SetTrigger("Attack2");
            comboStep = 0; // reset after hitting 2 hits
        }
    }
    protected override void SwapAnim()
    {
        Vector3 vector = InputManager.Instance.Vector;
        this.animator.SetFloat("isRunning", Mathf.Abs(vector.magnitude));
    }

   
}
