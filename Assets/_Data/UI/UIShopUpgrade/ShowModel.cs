using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShowModel : MonoBehaviourCtrl
{
    [SerializeField] protected Image image;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadImage();
    }

    protected virtual void LoadImage()
    {
        if (this.image != null) return;
        this.image = transform.GetComponent<Image>();
        Debug.Log(transform.name + "LoadImage", gameObject);
    }

    public virtual void ChangeModel(Sprite model)
    {
        this.image.sprite = model;
    }
}
