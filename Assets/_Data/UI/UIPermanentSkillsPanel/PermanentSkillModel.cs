using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PermanentSkillModel : ModelSkillCtrl
{
    [SerializeField] protected CanvasGroup canvasGroup;
    public CanvasGroup CanvasGroup => canvasGroup;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadCanvasGroup();
    }
    protected virtual void LoadCanvasGroup()
    {
        if (this.canvasGroup != null) return;
        this.canvasGroup = transform.GetComponent<CanvasGroup>();
        Debug.Log(transform.name + ": CanvasGroup", gameObject);
    }

    public virtual void SetActiveCanvasGroup(bool condition)
    {
        if (condition)
        {
            this.canvasGroup.enabled = true;
        }
        else
        {
            this.canvasGroup.enabled = false;
        }
    }
}
