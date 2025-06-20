using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamagePopupCtrl : MonoBehaviourCtrl
{
    [SerializeField] protected Transform pfDamagePopup;
    public Transform PfDamagePopup => pfDamagePopup;

   
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadPfDamagePopup();
    }
    public virtual void LoadPfDamagePopup()
    {
        if (this.pfDamagePopup != null) return;
        this.pfDamagePopup = Resources.Load<Transform>("DamagePopup" + "/" + transform.name);
        Debug.Log(transform.name + ": LoadPfDamagePopup", gameObject);
    }
}
