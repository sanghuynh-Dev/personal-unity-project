using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
public abstract class HoverButton : MonoBehaviourCtrl , IPointerEnterHandler ,IPointerExitHandler
{
    public void OnPointerEnter(PointerEventData eventData)
    {
        this.OnHover();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        this.ExitHover();
    }

    protected abstract void OnHover();
    protected virtual void ExitHover() { }
}
