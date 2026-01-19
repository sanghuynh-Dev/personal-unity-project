using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PointKillEnemy : MonoBehaviourCtrl
{
    [SerializeField] protected GameManager gameManager;
    public GameManager GameManager => gameManager;
    [SerializeField] protected int kills = 0;
    public int Kills => kills;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadGameManager();
    }
    protected virtual void LoadGameManager()
    {
        if (this.gameManager != null) return;
        this.gameManager = transform.parent.GetComponent<GameManager>();
        Debug.Log(transform.name + ": LoadGameManager", gameObject);
    }
    public virtual void AddKills(int add)
    {
        this.kills += add;

        LootBelt lootBelt = this.gameManager.GearCtrl.LootBelt;
        if (lootBelt == null) return;
        lootBelt.AddKill(add);
    }
}
