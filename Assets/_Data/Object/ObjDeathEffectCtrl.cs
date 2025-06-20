using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjDeathEffectCtrl : EnemyAbstractCtrl, IObjEventObserver
{
    [Header("ObjOfDeathEffect")]
    [SerializeField] protected List<Transform> listEffect;
    public List<Transform> ListEffect => listEffect;
   
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.enemyCtrl.LoadFadeAway();
        this.LoadListEffect();
    }
    protected override void OnEnable()
    {
        base.OnEnable();
        this.SetColor();
        //this.RegisterFadingEvents();
        this.DisableEffect();
    }

    protected virtual void SetColor()
    {
        Color finalColor = this.EnemyCtrl.SpriteRenderer.color;
        finalColor.a = 1f;
        this.EnemyCtrl.SpriteRenderer.color = finalColor;
    }

    protected virtual void LoadListEffect()
    {
        if (transform.childCount > 0) return;
        foreach (Transform child in transform)
        {
            this.listEffect.Add(child);
        }
    }
    protected virtual void DisableEffect()
    {
        this.enemyCtrl.LoadFadeAway();
        foreach (Transform child in transform)
        {
            child.gameObject.SetActive(false);
        }
    }
    protected virtual void OnableEffect()
    {
        foreach (Transform child in transform)
        {
            child.gameObject.SetActive(true);
        }
    }
    public virtual void IsDead()
    {
        this.enemyCtrl.FlipEnemy.FreezeAnim();
        this.StartEvent();

    }
    //protected virtual void RegisterFadingEvents()
    //{
    //    this.enemyCtrl.ControlDeathEffect.ObserverAdd(this);
    //}

    public void StartEvent()
    {
        this.enemyCtrl.EnemyFollowPlayer.gameObject.SetActive(false);
        this.enemyCtrl.EnemyImpact.SphereCollider.enabled = false;
        this.OnableEffect();
    }

    public void FinishEvent()
    {
        this.enemyCtrl.EnemyFollowPlayer.gameObject.SetActive(true);
        this.enemyCtrl.EnemyImpact.SphereCollider.enabled = true;
        this.DisableEffect();
    }
}
