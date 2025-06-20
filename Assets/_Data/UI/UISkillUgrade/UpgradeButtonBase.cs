using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public abstract class UpgradeButtonBase : MonoBehaviourCtrl
{
    [SerializeField] protected Button button;
    [SerializeField] protected UIButtonKey uIButtonKey;
    public UIButtonKey UIButtonKey => uIButtonKey;
    [SerializeField] protected TextMeshProUGUI tMPro;
    public TextMeshProUGUI TMPro => tMPro;
    public UnityEvent onClickEvents;
    protected override void OnEnable()
    {
        base.OnEnable();
        this.AddOnClickEvent();
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadUIButtomKey();
        this.LoadButton();
        this.LoadTextMeshProUGUI();
    }
    protected virtual void LoadUIButtomKey()
    {
        if (this.uIButtonKey != null) return;
        this.uIButtonKey = transform.parent.parent.GetComponent<UIButtonKey>();
        Debug.Log(transform.name + "LoadUIButtomKey", gameObject);
    }
    protected virtual void LoadButton()
    {
        if (this.button != null) return;
        this.button = transform.GetComponent<Button>();
        Debug.Log(transform.name + "LoadButton", gameObject);
    }

    protected virtual void LoadTextMeshProUGUI()
    {
        if (this.tMPro != null) return;
        this.tMPro = transform.Find("NoteSkill").GetComponent<TextMeshProUGUI>();
        Debug.Log(transform.name + "LoadTextMeshProUGUI", gameObject);
    }

    protected virtual void GetNameSkillForPanel()
    {
        PushToPanelPermanent.Instance.ChangeIndex(transform.name);
        Debug.LogWarning(transform.name);
    }
  
    protected override void AddOnClickEvent()
    {
        this.button.onClick.RemoveAllListeners();
        this.button.onClick.AddListener(this.OnClick);
    }
    protected abstract void OnClick();

}
