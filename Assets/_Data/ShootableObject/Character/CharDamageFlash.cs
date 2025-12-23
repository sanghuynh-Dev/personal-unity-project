using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharDamageFlash : DamageFlash
{
    [SerializeField] protected CharCtrl charCtrl;
    public CharCtrl CharCtrl => charCtrl;

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadCharCtrl();
    }

    protected virtual void LoadCharCtrl()
    {
        if (this.charCtrl != null) return;
        this.charCtrl = transform.parent.GetComponent<CharCtrl>();
        Debug.Log(transform.name + ": LoadCharCtrl", gameObject);
    }
    public override void LoadMaterial()
    {
        if (this.material != null) return;
        this.material = this.charCtrl.CharFlip.SpriteRenderer.material;
        //Debug.Log(transform.name + ": LoadMaterial", gameObject);
    }
}
