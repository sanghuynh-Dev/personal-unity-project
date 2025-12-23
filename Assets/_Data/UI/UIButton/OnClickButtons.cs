using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class OnClickButtons : MonoBehaviourCtrl
{
    [SerializeField] protected Button button;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadButton();
    }
    protected virtual void LoadButton()
    {
        if (this.button != null) return;
        this.button = transform.GetComponent<Button>();
        Debug.Log(transform.name + "LoadButton", gameObject);
    }
    protected override void Start()
    {
        base.Start();
        this.AddOnClickEvent();
    }
    protected override void AddOnClickEvent()
    {
        this.button.onClick.RemoveAllListeners();
        this.button.onClick.AddListener(this.Onclick);
    }

    protected virtual void Onclick()
    {
        EventSystem.current.SetSelectedGameObject(null);
    }
   
}
