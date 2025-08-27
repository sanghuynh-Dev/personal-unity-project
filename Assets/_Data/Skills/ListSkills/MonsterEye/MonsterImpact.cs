using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class MonsterImpact : MonoBehaviourCtrl
{
    [SerializeField] protected MonsterEyeCtrl monsterEyeCtrl;
    public MonsterEyeCtrl MonsterEyeCtrl => monsterEyeCtrl;
    [SerializeField] private float radius;
    [SerializeField] private float speedDealDamage;
    [SerializeField] private LayerMask enemyLayer;
    public bool isDamaging = false;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadMonsterEyeCtrl();
    }
    protected override void OnEnable()
    {
        base.OnEnable();
        this.StartDamageZone();

    }
    protected virtual void LoadMonsterEyeCtrl()
    {
        if (this.monsterEyeCtrl != null) return;
        this.monsterEyeCtrl = transform.parent.GetComponent<MonsterEyeCtrl>();
        Debug.Log(transform.name + ": LoadMonsterEyeCtrl", gameObject);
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
                this.MonsterEyeCtrl.MonsterEyeDamageSender.Send(enemy.transform.parent); 
            }
            yield return new WaitForSeconds(this.speedDealDamage);
        }
    }
    public virtual void SetStats(float radius)
    {
        this.radius = radius;
        this.speedDealDamage = monsterEyeCtrl.MonsterEye.countDownSkill;
        transform.localScale = Vector3.one * radius * 2f;
    }
}
