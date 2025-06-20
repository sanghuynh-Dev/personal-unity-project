using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerPart : MonoBehaviourCtrl
{
    public FadeWhenBehind_Tree parent;

    protected override void LoadComponents()
    {
        base.LoadComponents();
        parent = GetComponentInParent<FadeWhenBehind_Tree>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            parent.RegisterTriggerEnter(this);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            parent.RegisterTriggerExit(this);
        }
    }
}
