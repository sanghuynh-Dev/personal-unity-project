using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChangeAvatar : MonoBehaviourCtrl
{
    [SerializeField] protected Image image;

    protected override void Start()
    {
        base.Start();
        this.LoadAvatar();
    }

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadImage();
    }
    protected virtual void LoadImage()
    {
        if (this.image != null) return;
        this.image = transform.GetComponent<Image>();
        Debug.Log(transform.name + ": LoadImage", gameObject);
    }
    protected virtual void LoadAvatar()
    {
        Transform player = PlayerHolder.Instance.GetObj();
        Sprite sprite = player.GetComponent<CharCtrl>().CharacterDataSO.icon;
        this.image.sprite = sprite;
    }
}
