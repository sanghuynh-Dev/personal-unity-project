using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyManagerComponent : EnemyAbstractCtrl
{
    protected virtual void OnOffFlipEnemy(bool condition)
    {
        this.enemyCtrl.FlipEnemy.enabled = condition;
    }
}
