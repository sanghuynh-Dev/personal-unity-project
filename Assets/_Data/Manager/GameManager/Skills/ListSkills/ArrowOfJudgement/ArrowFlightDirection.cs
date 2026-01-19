using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrowFlightDirection : FlyDirection
{
    protected override void BulletFlyDirection()
    {
        transform.parent.parent.Translate(this.direction * this.speed * Time.fixedDeltaTime);
    }
}
