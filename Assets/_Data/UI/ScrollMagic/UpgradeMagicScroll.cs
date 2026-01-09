using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeMagicScroll : ModelSkillCtrl 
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
    protected override void OnEnable()
    {
        base.OnEnable();
        //this.ChangeTextWhenMaxLevel();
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
        if (this.CheckMaxLevel()) return;
        this.Upgrade();
        this.scrollMagicSlotItem.PushToPanelScrollMagic.MagicSkillScrollPanel.DespawnObj();
        this.scrollMagicSlotItem.PushToPanelScrollMagic.MagicSkillScrollPanel.UIScrollMagicCtrl.DisableChild();
    }
    
    protected virtual void Upgrade()
    {
        Transform prefab = this.scrollMagicSlotItem.skillNameInSlot;
        string nameSkill = this.scrollMagicSlotItem.skillNameInSlot.name;
        SkillAndGearAbstractManager skillAndGearAbstractManager = this.GetSkillOrGear(prefab);
        skillAndGearAbstractManager.SetActiveObj(nameSkill);
        int levelCurrent = skillAndGearAbstractManager.GetLevel("LevelCurrent", nameSkill);
        int levelMax = skillAndGearAbstractManager.GetLevel("LevelMax", nameSkill);
        if (levelCurrent >= levelMax) return;
        levelCurrent++;
        skillAndGearAbstractManager.SetLevels(levelCurrent, nameSkill);
        this.UpgradeIndex(skillAndGearAbstractManager, levelCurrent, nameSkill);
        this.GetNameSkillForPanel(prefab);
    }

    public virtual void ChangeTextWhenMaxLevel()
    {
        if (!this.CheckMaxLevel()) return;
        this.textMeshProUGUI.SetText("Max");
    }
    protected virtual SkillAndGearAbstractManager GetSkillOrGear(Transform nameSkillOrGear)
    {
        SkillCode skillCode = this.scrollMagicSlotItem.PushToPanelScrollMagic.skillCode;
        if(skillCode == SkillCode.Skills)
        {
            return GameManager.Instance.SkillCtrl.SkillManager.GetSkillAndGearAbstractManager();
        }
        else
        {
            return GameManager.Instance.GearCtrl.GearManager.GetSkillAndGearAbstractManager();
        }
    }
    protected virtual void UpgradeIndex(SkillAndGearAbstractManager CommonManager, int levelCurrent, string name)
    {
        SkillsStat skillsStat = CommonManager.GetSkillsStat(levelCurrent, name);

        CommonManager.SetIndex(skillsStat, name);
    }
    protected virtual void GetNameSkillForPanel(Transform nameSkillOrGear)
    {
        SkillCode skillCode = this.scrollMagicSlotItem.PushToPanelScrollMagic.skillCode;
        PermanentSkillPanelCtrl.Instance.CheckSkillAndChangeStat(nameSkillOrGear, skillCode);
        Debug.LogWarning(transform.name);
    }

    protected virtual bool CheckMaxLevel()
    {
        Transform prefab = this.scrollMagicSlotItem.skillNameInSlot;
        SkillAndGearAbstractManager skillAndGearAbstractManager = this.GetSkillOrGear(prefab);
        return skillAndGearAbstractManager.IsMaxUpgrade(prefab);
    }
}
