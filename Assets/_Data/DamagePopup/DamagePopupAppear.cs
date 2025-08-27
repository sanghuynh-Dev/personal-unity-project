using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DamagePopupAppear : DamagePopupabstract
{
    [SerializeField] protected TextMeshPro textMesh;
    [SerializeField] protected float moveYSpeed = 1f;
    [SerializeField] protected float disAppearTimer = 1f;
    [SerializeField] protected float disAppearSpeed = 3f;
    [SerializeField] protected Color textColor;

    protected virtual void FixedUpdate()
    {
        this.AnimDamagePopup();
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        disAppearTimer = 1f;
        disAppearSpeed = 3f;
        textColor.a = 1f; 
        textMesh.color = textColor;
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadTextMeshPro();
    }

    public virtual void LoadTextMeshPro()
    {
        if (this.textMesh != null) return;
        this.textMesh = transform.GetComponent<TextMeshPro>();
        Debug.Log(transform.name + ": LoadTextMeshPro", gameObject);
    }


    public virtual void Setup(float damageAmount)
    {
        this.textMesh.SetText(damageAmount.ToString());
        this.textColor = this.textMesh.color;
        this.disAppearTimer = 1f;
    }

  
    protected virtual void AnimDamagePopup()
    {
        transform.parent.position += new Vector3(0, this.moveYSpeed) * Time.fixedDeltaTime;
        this.disAppearTimer -= Time.fixedDeltaTime;
        if (this.disAppearTimer < 0)
        {
            this.textColor.a -= this.disAppearSpeed * Time.fixedDeltaTime;
            this.textMesh.color = this.textColor;
        }
        if (this.textColor.a > 0) return;
        this.damagePopupCtrl.DamagePopupDespawn.DespawnObj();
    }
}
