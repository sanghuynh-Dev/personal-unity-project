using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public abstract class UpgradeButtonBase : OnClickButtons
{
   
    [SerializeField] protected UIButtonKey uIButtonKey;
    public UIButtonKey UIButtonKey => uIButtonKey;
    [SerializeField] protected TextMeshProUGUI tMPro;
    public TextMeshProUGUI TMPro => tMPro;
    public SkillCode skillCode;
    protected override void OnEnable()
    {
        base.OnEnable();
        this.AddOnClickEvent();
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadUIButtomKey();
        this.LoadTextMeshProUGUI();
    }
    
    protected virtual void LoadUIButtomKey()
    {
        if (this.uIButtonKey != null) return;
        this.uIButtonKey = transform.parent.parent.GetComponent<UIButtonKey>();
        Debug.Log(transform.name + "LoadUIButtomKey", gameObject);
    }
   
    protected virtual void LoadTextMeshProUGUI()
    {
        if (this.tMPro != null) return;
        this.tMPro = transform.Find("NoteSkill").GetComponent<TextMeshProUGUI>();
        Debug.Log(transform.name + "LoadTextMeshProUGUI", gameObject);
    }

    protected virtual void GetNameSkillForPanel()
    {
        PermanentSkillPanelCtrl.Instance.CheckSkillAndChangeStat(transform, skillCode);
        Debug.LogWarning(transform.name);
    }


   
}
