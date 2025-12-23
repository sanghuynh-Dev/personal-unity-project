using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExplosionImpact : MonoBehaviourCtrl
{
    [SerializeField] protected RandomEventCtrl randomEventCtrl;
    public RandomEventCtrl RandomEventCtrl => randomEventCtrl;
    [SerializeField] private float radius;
    [SerializeField] private float speedDealDamage;
    [SerializeField] private LayerMask enemyLayer;
    public bool isDamaging = false;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadRandomEventCtrl();
    }
    protected override void OnEnable()
    {
        base.OnEnable();
        this.StartDamageZone();

    }
    protected virtual void LoadRandomEventCtrl()
    {
        if (this.randomEventCtrl != null) return;
        this.randomEventCtrl = transform.parent.GetComponent<RandomEventCtrl>();
        Debug.Log(transform.name + ": LoadRandomEventCtrl", gameObject);
    }
    protected virtual void StartDamageZone()
    {
        if (!isDamaging)
            StartCoroutine(DealDamageInArea());
        else
        {
            isDamaging = false;
            StartCoroutine(DealDamageInArea());
        }
    }

    protected virtual IEnumerator DealDamageInArea()
    {
        isDamaging = true;
        while (isDamaging)
        {
            Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, this.radius, enemyLayer);
            foreach (Collider2D enemy in enemies)
            {
                this.randomEventCtrl.DamageSender.Send(enemy.transform.parent);
            }
            yield return new WaitForSeconds(this.speedDealDamage);
        }
    }
}
