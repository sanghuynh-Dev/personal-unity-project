using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MagicScrollFollowPlayer : ItemFollowPlayer
{
    [SerializeField] protected MagicScrollCtrl magicScrollCtrl;
    public MagicScrollCtrl MagicScrollCtrl => magicScrollCtrl;
    protected override void OnEnable()
    {
        base.OnEnable();
        this.alreadyAdded = false;
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadMagicScrollCtrl();
    }
    protected virtual void LoadMagicScrollCtrl()
    {
        if (this.magicScrollCtrl != null) return;
        this.magicScrollCtrl = transform.parent.GetComponent<MagicScrollCtrl>();
        Debug.Log(transform.name + ": LoadMagicScrollCtrl", gameObject);
    }

    protected override void Event()
    {
        this.magicScrollCtrl.MagicScrollSelectionUI.OnEnableScroll();
    }
}
