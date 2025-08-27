using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlashAnimationEvent : MonoBehaviourCtrl
{
    [SerializeField] protected SlashCtrl slashCtrl;
    public SlashCtrl SlashCtrl => slashCtrl;
    
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadSlashCtrl();
    }
   
    protected virtual void LoadSlashCtrl()
    {
        if (this.slashCtrl != null) return;
        this.slashCtrl = transform.parent.GetComponent<SlashCtrl>();
        Debug.Log(transform.name + ": LoadSlashCtrl", gameObject);
    }

    protected virtual void CallDespawn()
    {
        this.slashCtrl.SlashDespawn.DespawnObj();
    }
}
