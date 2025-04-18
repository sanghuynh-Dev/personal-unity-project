using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExperiencePoint : EventItemPickUp
{
    public override void EventPickUp()
    {
        float pointEXP = itemSOCtrl.ItemSo.ExperienceNumber;
        GameManager.Instance.Level.GainExperience(pointEXP);
        ItemSpawner.Instance.Despawn(transform.parent);
    }
}
