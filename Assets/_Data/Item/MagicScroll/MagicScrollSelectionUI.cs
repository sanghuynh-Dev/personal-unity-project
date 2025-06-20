using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MagicScrollSelectionUI : EventItemPickUp
{
    public override void EventPickUp()
    {
        UIScrollMagicCtrl.Instance.EnableChild();
    }

}
