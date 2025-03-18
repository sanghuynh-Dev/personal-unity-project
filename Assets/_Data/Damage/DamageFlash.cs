using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageFlash : EnemyAbstractCtrl
{
    [SerializeField] protected Color _colorFlash = Color.white;
    [SerializeField] protected float flashTimer = 0.25f;

    [SerializeField] protected Material material;

    private Coroutine DamageFlashCoroutine;


    protected override  void OnEnable()
    {
        this.LoadMaterial();
        this.SetFlashAmount(0);
    }
    public virtual void LoadMaterial()
    {
        if (this.material != null) return;
        this.material = this.enemyCtrl.FlipEnemy.SpriteRenderer.material;
        //Debug.Log(transform.name + ": LoadMaterial", gameObject);
    }

    public virtual void CallDamageFlash()
    {
        if (transform.parent.gameObject.activeInHierarchy == false) return;
        this.DamageFlashCoroutine = StartCoroutine(this.DamageFlasher());
    }
    protected IEnumerator DamageFlasher()
    {
        Debug.Log("calldamageflash: ");

        this.SetColor();

        float elapsedTime = 0f;
        float currentAmount = 0f;
        while(elapsedTime < this.flashTimer)
        {
            elapsedTime += Time.deltaTime;

            currentAmount = Mathf.Lerp(1f, 0f, (elapsedTime / this.flashTimer));
            this.SetFlashAmount(currentAmount);
            yield return null;
        }
    }

    protected virtual void SetFlashAmount(float amount)
    {
        this.material.SetFloat("_FlashAmount", amount);
    }
    protected virtual void SetColor()
    {
        this.material.SetColor("_FlashColor", _colorFlash);
    }
}
