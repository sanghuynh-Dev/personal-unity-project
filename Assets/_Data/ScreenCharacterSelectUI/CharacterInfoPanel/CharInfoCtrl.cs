using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharInfoCtrl : MonoBehaviourCtrl
{
    [SerializeField] protected List<Transform> charStats;
   

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadListCharStats();
    }
    protected virtual void LoadListCharStats()
    {
        if (this.charStats.Count > 0 ) return;
        foreach(Transform child in transform)
        {
            CharacterStats characterStats = child.GetComponent<CharacterStats>();
            if (characterStats == null) continue;
            this.charStats.Add(child);
        }
    }
    
    public virtual void LoadStats(CharacterDataSO characterDataSO)
    {
        this.charStats[1].GetComponent<DamageStats>().UpdateStats(characterDataSO.damage);
        this.charStats[0].GetComponent<HealthStats>().UpdateStats(characterDataSO.maxHp);
        this.charStats[2].GetComponent<SpeedStats>().UpdateStats(characterDataSO.moveSpeed);
    }
}
