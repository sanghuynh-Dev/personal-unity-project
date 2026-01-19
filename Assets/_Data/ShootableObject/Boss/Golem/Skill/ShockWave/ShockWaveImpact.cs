using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShockWaveImpact : MonoBehaviourCtrl
{
    [SerializeField] protected ShockWaveCtrl shockWaveCtrl;
    public ShockWaveCtrl ShockWaveCtrl => shockWaveCtrl;
    [SerializeField] protected LayerMask layer;
    protected override void OnEnable()
    {
        base.OnEnable();
        StartCoroutine(this.ImpactObj());
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadShockWaveCtrl();
    }
    protected virtual void LoadShockWaveCtrl()
    {
        if (this.shockWaveCtrl != null) return;
        this.shockWaveCtrl = transform.parent.GetComponent<ShockWaveCtrl>();
        Debug.Log(transform.name + ": LoadShockWaveCtrl", gameObject);
    }
    protected virtual IEnumerator ImpactObj()
    {
        while (true)
        {
            float radius = transform.parent.localScale.x / 1.5f;
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, radius,this.layer);
            foreach (var hit in hits)
            {
                if (!hit.CompareTag("Player")) continue;
                float dist = Vector2.Distance(hit.transform.position, transform.position);
                if (Mathf.Abs(dist - radius) <= 0.1f)
                    this.shockWaveCtrl.ShockWaveDamageSender.Send(hit.transform.parent);
            }
            yield return null;
        }
        
    }
}
