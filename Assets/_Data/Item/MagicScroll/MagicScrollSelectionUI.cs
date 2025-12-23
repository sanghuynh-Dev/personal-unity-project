using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MagicScrollSelectionUI : MonoBehaviourCtrl
{
    [SerializeField] protected MagicScrollCtrl magicScrollCtrl;
    public MagicScrollCtrl MagicScrollCtrl => magicScrollCtrl;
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
    public virtual void OnEnableScroll()
    {
        UIScrollMagicCtrl.Instance.EnableChild();
        this.magicScrollCtrl.HandleComponent(false);
    }

}
