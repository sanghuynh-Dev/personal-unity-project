using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDirectionWhenDie : EnemyAbstractCtrl
{
    [SerializeField] protected float currentTime = 0f;

    [SerializeField] protected SpriteRenderer spriteRenderer;
    public SpriteRenderer SpriteRenderer => spriteRenderer;
    [SerializeField] protected float elapsed;
    public float Elapsed => elapsed;
    
    [SerializeField] protected float timeSpeed = 1f;
    public float TimeSpeed => timeSpeed;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadSpriteRenderer();
    }

    protected virtual void LoadSpriteRenderer()
    {
        if (this.spriteRenderer != null) return;
        this.spriteRenderer = transform.GetComponent<SpriteRenderer>();
        Debug.Log(transform.name + ": LoadSpriteRenderer", gameObject);
    }

    public virtual void IsDead(float hp)
    {
        if (hp > 0) return;
        StartCoroutine(this.AlphaColor());
    }
    protected IEnumerator AlphaColor()
    {
        while(this.elapsed < this.timeSpeed)
        {
            this.elapsed += Time.deltaTime;
            
            Color color = this.spriteRenderer.color;
            color.a = Mathf.Lerp(1f,0f, this.elapsed / this.timeSpeed);
            this.spriteRenderer.color = color;
            yield return null;
        }

        Color finalColor = this.spriteRenderer.color;
        finalColor.a = 0f;
        this.spriteRenderer.color = finalColor;
    }
}
