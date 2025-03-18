using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharDamageReceiver : DamageReceiver
{
    [SerializeField] protected CharCtrl charCtrl;
    public CharCtrl CharCtrl => charCtrl;
    protected override void Start()
    {
        base.Start();
        this.ReBorn();
    }
    protected override void LoadComponent()
    {
        base.LoadComponent();
        this.LoadCharCtrl();
    }
    protected virtual void LoadCharCtrl()
    {
        if (this.charCtrl != null) return;
        this.charCtrl = transform.parent.GetComponent<CharCtrl>();
        Debug.Log(transform.name + ": LoadCharCtrl", gameObject);
    }
    protected override void ReBorn()
    {
        this.maxHp = this.charCtrl.ShootableObjectSO.maxHp;
        this.hp = this.maxHp;
    }
    protected override IEnumerator OnDeadStartCoroutine()
    {
        yield return 0;
    }

}
