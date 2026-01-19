using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LootBelt : GearStatCtrl
{
    [SerializeField] protected int killCount;
    [SerializeField] protected int amountOfCoinsGain = 1;

    protected virtual void Update()
    {
        this.GainCoinFromKill();
    }
    protected override void OnEnable()
    {
        base.OnEnable();
        this.gearCtrl.LoadLootBelt();
    }
    protected virtual void GainCoinFromKill()
    {
        if(this.killCount >= this.objNumber)
        {
            this.killCount = 0;
            GameManager.Instance.CoinManager.AddCoinsLootBetl(this.amountOfCoinsGain);
        }
    }
    public virtual void AddKill(int add)
    {
        this.killCount += add;
    }
    public override void SetIndex(SkillsStat skillsIndex)
    {
        base.SetIndex(skillsIndex);
        if (this.levelCurrent >= 3) this.amountOfCoinsGain = 3;
    }
}
