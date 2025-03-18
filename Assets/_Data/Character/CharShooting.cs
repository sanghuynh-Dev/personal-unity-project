using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharShooting : ObjShooting
{
    protected override bool IsShooting()
    {
        this.isShooting = InputManager.Instance.Firing == 1;
        return this.isShooting;
    }
}
