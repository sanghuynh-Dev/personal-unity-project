using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageFlash : MonoBehaviourCtrl
{
    [SerializeField] protected Color _colorFlash = Color.white;
    [SerializeField] protected float flashTimer = 0.25f;

    [SerializeField] protected Material material;

    private Coroutine DamageFlashCoroutine;
    protected override void OnEnable()
    {
        this.LoadMaterial();
        this.SetFlashAmount(0);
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
    public virtual void LoadMaterial() { }

    protected virtual void SetFlashAmount(float amount)
    {
        this.material.SetFloat("_FlashAmount", amount);
    }
    protected virtual void SetColor()
    {
        this.material.SetColor("_FlashColor", _colorFlash);
    }
}
