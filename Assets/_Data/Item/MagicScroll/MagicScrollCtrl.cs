using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MagicScrollCtrl : ItemSOCtrl
{
    protected override void OnEnable()
    {
        base.OnEnable();
        this.AddItem();
    }

    protected virtual void AddItem()
    {
        ItemSpawner.Instance.GetItemSo(this.transform);
    }
}
