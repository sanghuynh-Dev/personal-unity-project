using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HoverSlotCursor : HoverButton
{
    [SerializeField] protected Transform slotCursor;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadSlotCursor();
    }

    protected virtual void LoadSlotCursor()
    {
        if (this.slotCursor != null) return;
        this.slotCursor = transform.Find("SlotCursor");
        this.OnOffSlotCursor(false);
    }
    protected override void OnHover()
    {
        this.OnOffSlotCursor(true);
    }

    protected override void ExitHover()
    {
        this.OnOffSlotCursor(false);
    }

    public virtual void OnOffSlotCursor(bool condition)
    {
        this.slotCursor.gameObject.SetActive(condition);
    }
}
