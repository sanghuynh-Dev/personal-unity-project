using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PanelRunCompleteCtrl : SingletonCtrl<PanelRunCompleteCtrl>
{
    protected override void Start()
    {
        base.Start();
        this.OnOffPanel(false);
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.OnOffPanel(false);
    }
    public virtual void OnOffPanel(bool condition)
    {
        foreach(Transform child in transform)
        {
            child.gameObject.SetActive(condition);
        }
        if(condition) PauseManager.Instance.PauseGame();
    }
}
