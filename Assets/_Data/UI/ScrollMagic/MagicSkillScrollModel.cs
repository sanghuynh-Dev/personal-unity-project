using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MagicSkillScrollModel : ModelSkillCtrl 
{
    [Header("MagicSkillScrollModel")]
    [SerializeField] protected Button button;
    [SerializeField] protected ScrollMagicSlotItem scrollMagicSlotItem;
    public ScrollMagicSlotItem ScrollMagicSlotItem => scrollMagicSlotItem;
   
    protected override void Awake()
    {
        base.Awake();
        this.AddOnClickEvent();
    }
   
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadButton();
        this.LoadScrollMagicSlotItem();
    }
    protected virtual void LoadScrollMagicSlotItem()
    {
        if (this.scrollMagicSlotItem != null) return;
        this.scrollMagicSlotItem = transform.parent.GetComponent<ScrollMagicSlotItem>();
        Debug.Log(transform.name + ": LoadScrollMagicSlotItem", gameObject);
    }
    protected virtual void LoadButton()
    {
        if (this.button != null) return;
        this.button = transform.GetComponent<Button>();
        Debug.Log(transform.name + ": LoadButton", gameObject);
    }
    protected override void AddOnClickEvent()
    {
        //this.button.onClick.RemoveAllListeners();
        this.button.onClick.AddListener(this.OnClick);
    }

    protected virtual void OnClick()
    {
        if (this.scrollMagicSlotItem.skillNameInSlot == null) return;
        this.SkillLevelUp();
        this.LoadPanel();
        this.scrollMagicSlotItem.PushToPanelScrollMagic.MagicSkillScrollPanel.DespawnObj();
        this.scrollMagicSlotItem.PushToPanelScrollMagic.MagicSkillScrollPanel.UIScrollMagicCtrl.DisableChild();
    }
    
    protected virtual void LoadPanel()
    {
        SkillCode skillCode = this.scrollMagicSlotItem.PushToPanelScrollMagic.skillCode;
        this.scrollMagicSlotItem.PushToPanelScrollMagic.GetListSkills(this.scrollMagicSlotItem.skillNameInSlot,skillCode);
    }
    protected virtual void SkillLevelUp()
    {
        Transform skillInSlot = this.scrollMagicSlotItem.skillNameInSlot;
        UpgradeButtonBase upgradeButtonBase = skillInSlot.GetComponent<UpgradeButtonBase>();
        Transform skillFromGameManager = this.GearOrSkill(skillInSlot.name,upgradeButtonBase.skillCode);
        if (skillFromGameManager == null) return;
        StatsAbstractCtrl statsAbstractCtrl = skillFromGameManager.GetComponent<StatsAbstractCtrl>();
        statsAbstractCtrl.SkillLevelUp();
    }

    public virtual Transform GearOrSkill(string name, SkillCode skillCode)
    {
        Transform gameManager = GameManager.Instance.transform;
        foreach (Transform child in gameManager)
        {
            if (child.name != skillCode.ToString()) continue;
            return this.GetPrefab(child,name);
        }
        return null;
    }
    protected virtual Transform GetPrefab(Transform obj,string name)
    {
        foreach (Transform child in obj)
        {
            if (child.name != name) continue;
            return child;
        }
        return null;
    }
}
