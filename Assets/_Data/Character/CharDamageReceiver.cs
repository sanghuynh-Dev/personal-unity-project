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
    public override void ReBorn()
    {
        int level = ShopUpgradeManagerInRun.Instance.GetLevel("HP");
        this.maxHp = this.charCtrl.CharacterDataSO.maxHp;
        float hpBonusFromShop = Mathf.Round((level * 0.05f) * 10f) / 10f;
        float hpTotal = (this.maxHp * hpBonusFromShop) + this.maxHp;
        this.maxHp = hpTotal;
        this.hp = this.maxHp;
    }
    protected override IEnumerator OnDeadStartCoroutine()
    {
        PanelRunCompleteCtrl.Instance.OnOffPanel(true);
        yield break;
    }

}
