using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharInfoCtrl : MonoBehaviourCtrl
{
    [SerializeField] protected List<Transform> charStats;

    [SerializeField] protected AvatarChar avatarChar;
    [SerializeField] protected NameChar nameChar;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadListCharStats();
        this.LoadAvatarChar();
        this.LoadNameChar();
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
    
    protected virtual void LoadAvatarChar()
    {
        if (this.avatarChar != null) return;
        this.avatarChar = transform.GetComponentInChildren<AvatarChar>();
    }
    protected virtual void LoadNameChar()
    {
        if (this.nameChar != null) return;
        this.nameChar = transform.GetComponentInChildren<NameChar>();
    }
    public virtual void LoadStats(CharacterDataSO characterDataSO)
    {
        this.charStats[1].GetComponent<DamageStats>().UpdateStats(characterDataSO.damage);
        this.charStats[0].GetComponent<HealthStats>().UpdateStats(characterDataSO.maxHp);
        this.charStats[2].GetComponent<SpeedStats>().UpdateStats(characterDataSO.moveSpeed);
        this.avatarChar.ChangeAvatar(characterDataSO);
        this.nameChar.ChangeName(characterDataSO);
    }
}
