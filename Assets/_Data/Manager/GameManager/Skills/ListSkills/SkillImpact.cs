using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class SkillImpact : SkillCtrlAbstract
{
    protected void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Enemy")) return;
        //Debug.LogWarning("name: " + collision.name);
        //var enemy = collision.transform.parent;
        //if (this.damagedEnemis.Contains(enemy)) return;
        //this.damagedEnemis.Add(enemy);
        //this.magicBookCtrl.DamageSender.Send(enemy);
        this.skillsCtrl.SkillDamageSender.Send(collision.transform.parent);
    }
}


