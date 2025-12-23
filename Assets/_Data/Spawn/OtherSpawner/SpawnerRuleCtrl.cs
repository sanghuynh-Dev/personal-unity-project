using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class SpawnerRuleCtrl : MonoBehaviourCtrl
{
    [SerializeField] protected List<SpawnRule> spawnRule;
    protected virtual void ControlSpawn() { }
    protected virtual IEnumerator CoroutineControlSpawn() { yield break; }

}
