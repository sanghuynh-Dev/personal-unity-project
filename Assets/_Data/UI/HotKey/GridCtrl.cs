using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridCtrl : MonoBehaviourCtrl
{
    [SerializeField] protected CtrlHotKey ctrlHotKey;
    public CtrlHotKey CtrlHotKey => ctrlHotKey;
    [SerializeField] protected List<Transform> slotButton;
    public List<Transform> SlotButton => slotButton;

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadCtrlHotKey();
        this.LoadSlotGroup();
    }
    protected override void OnDisable()
    {
        this.DespawnChild();
    }
    protected override void OnEnable()
    {
        base.OnEnable();
        StartCoroutine(this.PushSkillIntoSlot());
    }
    protected virtual void LoadCtrlHotKey()
    {
        if (this.ctrlHotKey != null) return;
        this.ctrlHotKey = transform.parent.GetComponent<CtrlHotKey>();
        Debug.Log(transform.name + "LoadCtrlHotKey", gameObject);
    }
    protected virtual void LoadSlotGroup()
    {
        if (this.slotButton.Count > 0) return;
        foreach (Transform obj in transform)
        {
            this.slotButton.Add(obj);
        }
        Debug.Log(transform.name + "LoadSlotGroup", gameObject);
    }
   
    protected virtual IEnumerator PushSkillIntoSlot()
    {
        yield return StartCoroutine(this.ctrlHotKey.SkillRandom.LoadSkill());
        this.SpawnSkills();
    }
    protected virtual void SpawnSkills()
    {
        foreach(Transform slotSkill in this.slotButton)
        {
            Transform prefabSkill = this.ctrlHotKey.SkillRandom.RandomSkill();
            if (prefabSkill == null) continue;
            prefabSkill.SetPositionAndRotation(Vector3.zero, Quaternion.identity);

            prefabSkill.SetParent(slotSkill,false);

            prefabSkill.gameObject.SetActive(true);
        }
    }
    public virtual void DespawnChild()
    {
        foreach(Transform parent in this.slotButton)
        {
            foreach (Transform child in parent.transform)
            {
                UIButtonSkillSpawner.Instance.NewDespawn(child);
            }
        }
    }
    
    protected virtual bool CheckIsThereAnObj(Transform obj)
    {
        if (obj.childCount > 0) return true;
        return false;
    }
}
