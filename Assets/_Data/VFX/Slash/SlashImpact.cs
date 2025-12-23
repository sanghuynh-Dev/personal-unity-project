using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlashImpact : MonoBehaviourCtrl
{
    [SerializeField] protected SlashCtrl slashCtrl;
    public SlashCtrl SlashCtrl => slashCtrl;
    private HashSet<Transform> damagedEnemis = new();
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadSlashCtrl();
    }
    protected override void OnEnable()
    {
        base.OnEnable();
        this.damagedEnemis.Clear();
    }
   
    protected virtual void LoadSlashCtrl()
    {
        if (this.slashCtrl != null) return;
        this.slashCtrl = transform.parent.GetComponent<SlashCtrl>();
        Debug.Log(transform.name + ": LoadSlashCtrl", gameObject);
    }

    protected void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Enemy")) return;
        //Debug.LogWarning("name: " + collision.name);
        var enemy = collision.transform.parent;
        //if (this.damagedEnemis.Contains(enemy)) return;
        this.damagedEnemis.Add(enemy);
        this.slashCtrl.SlashDamageSender.Send(enemy);
    }
}
