using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LunebladeCombat : AnimChar
{
    private int comboStep = 0;              
    private float lastAttackTime = 0f;      
    private float comboDelay = 0.7f;
    protected override void OnEnable()
    {
        base.OnEnable();
        InputManager.Instance.EscapeEvent += OnAttack;
    }
    protected override void OnDisable()
    {
        base.OnDisable();
        InputManager.Instance.EscapeEvent -= OnAttack;
    }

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
}
