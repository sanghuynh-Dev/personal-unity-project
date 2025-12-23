using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class SpecialEnemy : MonoBehaviourCtrl
{
    [SerializeField] protected SpecialEnemyCtrl specialEnemyCtrl;
    public SpecialEnemyCtrl SpecialEnemyCtrl => specialEnemyCtrl;
    [SerializeField] protected int count = 0;
    [SerializeField] protected int limit = 14;
    [SerializeField] protected string namePrefab = "Bat";

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadSpecialEnemyCtrl();
    }
    protected virtual void LoadSpecialEnemyCtrl()
    {
        if (this.specialEnemyCtrl != null) return;
        this.specialEnemyCtrl = transform.GetComponent<SpecialEnemyCtrl>();
        Debug.Log(transform.name + ": LoadSpecialEnemyCtrl", gameObject);
    }
    protected virtual IEnumerator HandleComponent(Transform prefabObj, Vector3 pos)
    {
        prefabObj.GetComponent<EnemyCtrl>().EnemyFollowPlayer.enabled = false;
        prefabObj.GetComponent<EnemyCtrl>().EnemyPhysicCollider.OnOffCollider(false);
        this.SetParentAndOn(prefabObj, pos);
        yield return new WaitForSeconds(0.2f);
        prefabObj.GetComponent<EnemyCtrl>().FlipEnemy.enabled = false;
        prefabObj.GetComponent<EnemyCtrl>().AnglePlayer.enabled = false;
    }

    protected virtual void SetParentAndOn(Transform prefabObj, Vector3 pos)
    {
        prefabObj.SetParent(this.specialEnemyCtrl.Holder, false);
        prefabObj.SetPositionAndRotation(pos, Quaternion.identity);
        prefabObj.gameObject.SetActive(true);
    }
    public abstract void Spawner();

}
