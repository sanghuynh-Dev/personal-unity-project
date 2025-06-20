using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ModelDefault : MonoBehaviourCtrl
{
    [SerializeField] protected Image image;
    public Image Image => image;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadImage();
    }
    protected virtual void LoadImage()
    {
        if (this.image != null) return;
        this.image = transform.GetComponentInChildren<Image>();
        Debug.Log(transform.name + ": LoadImage", gameObject);
    }

    public virtual void SetActiveImage(bool condition)
    {
        if (condition) 
        {
            this.image.enabled = true;
        }
        else
        {
            this.image.enabled = false;
        }
    }
}
