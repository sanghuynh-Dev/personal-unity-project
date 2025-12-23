using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SkillRandom : MonoBehaviourCtrl
{
    [Header("SkillRandom")]
    [SerializeField] protected UIButtonSkillSpawner uIButtonSkillSpawner;
    public UIButtonSkillSpawner UIButtonSkillSpawner => uIButtonSkillSpawner;
    [SerializeField] protected UIButtonKey uIButtonKey;
    public UIButtonKey UIButtonKey => uIButtonKey;

    [SerializeField] protected List<Transform> skills = new();

    [SerializeField] protected int limitSkill = 4;
    [SerializeField] protected int countSkill = 0;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadUIButtonSkillSpawner();
        this.LoadUIButtomKey();

    }
    protected virtual void LoadUIButtomKey()
    {
        if (this.uIButtonKey != null) return;
        this.uIButtonKey = transform.GetComponent<UIButtonKey>();
        Debug.Log(transform.name + "LoadUIButtomKey", gameObject);
    }
    protected virtual void LoadUIButtonSkillSpawner()
    {
        if (this.uIButtonSkillSpawner != null) return;
        this.uIButtonSkillSpawner = transform.GetComponent<UIButtonSkillSpawner>();
        Debug.Log(transform.name + "LoadUIButtonSkillSpawner", gameObject);
    }

    public virtual IEnumerator LoadSkill()
    {
        this.RemoveSkill();
        this.AddSkill();

        yield return null;
    }
    protected virtual void AddSkill()
    {
        this.skills = this.uIButtonSkillSpawner.GetListObj();
        this.RemoveSkillMax();
    }
    public virtual void RemoveSkill()
    {
        this.skills.Clear();
        this.countSkill = 0;

    }
    public virtual Transform RandomSkill()
    {
        string nameSkill = this.GetNameSkill();
        Transform newPrefab = this.uIButtonSkillSpawner.Spawn(nameSkill, Vector3.zero, Quaternion.identity);
        return newPrefab;
    }
    protected virtual void RemoveSkillMax()
    {
        if (this.skills.Count <= 0) return;
        Transform obj;
        for (int i = 0; i < this.skills.Count; i++)
        {
            obj = this.skills[i];
            if (this.RemoveIndexBasic(obj)) continue;
            if (!this.CheckSkillMax(obj)) continue;
            this.skills.Remove(obj);
        }
    }
    protected virtual bool CheckSkillMax(Transform prefab)
    {
        Transform obj = GameManager.Instance.transform;
        string nameType = prefab.GetComponent<UpgradeButtonBase>().skillCode.ToString();
        foreach(Transform child in obj)
        {
            if (child.name != nameType) continue;
            SkillAndGearAbstractManager skillAndGearAbstractManager = child.GetComponent<SkillAndGearAbstractManager>();
            return skillAndGearAbstractManager.IsMaxUpgrade(prefab);
        }
        return false;
    }

    protected virtual bool RemoveIndexBasic(Transform obj)
    {
        UpgradeIndexBasic upgradeIndexBasic = obj.GetComponent<UpgradeIndexBasic>();
        if (upgradeIndexBasic == null) return false;
        return true;
    }
    protected virtual string GetNameSkill()
    {
        if (this.skills.Count == 0) return null;
        if (this.IsCheckFull()) this.RemoveSkill();
        int index = Random.Range(0, this.skills.Count);
        Transform obj = this.skills[index];
        this.skills.Remove(obj);
        return obj.name;
    }

    protected virtual bool IsCheckFull()
    {
        if (this.countSkill >= this.limitSkill) return true;
        this.countSkill++;
        return false;
    }
}
