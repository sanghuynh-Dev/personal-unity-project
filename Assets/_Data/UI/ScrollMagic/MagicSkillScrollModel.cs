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
        this.SkillLevelUp();
        PushToPanelPermanent.Instance.GetListSkills();
        this.scrollMagicSlotItem.PushToPanelScrollMagic.DespawnObj();
        this.scrollMagicSlotItem.PushToPanelScrollMagic.MagicSkillScrollPanel.UIScrollMagicCtrl.DisableChild();
    }

    protected virtual void SkillLevelUp()
    {
        string skillNameInSlot = this.scrollMagicSlotItem.skillNameInSlot;
        Transform skillFromGameManager = GameManager.Instance.SkillCtrl.SkillManager.GetSkillByString(skillNameInSlot);
        if (skillFromGameManager == null) return;
        Skill_IndexCtrl skill_IndexCtrl = skillFromGameManager.GetComponent<Skill_IndexCtrl>();
        skill_IndexCtrl.SkillLevelUp();
    }
}
