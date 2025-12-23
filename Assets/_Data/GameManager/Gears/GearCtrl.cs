using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GearCtrl : MonoBehaviourCtrl
{
    [SerializeField] protected LuckyBread luckyBread;
    public LuckyBread LuckyBread => luckyBread;
    [SerializeField] protected GameManager gameManager;
    public GameManager GameManager => gameManager;
    [SerializeField] protected GearManager gearManager;
    public GearManager GearManager => gearManager;
    [SerializeField] protected TreasureMap treasureMap;
    public TreasureMap TreasureMap => treasureMap;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadLuckyBread();
        this.LoadGearManager();
        this.LoadGameManager();
        this.LoadTreasureMap();

    }
    public virtual void LoadTreasureMap()
    {
        if (this.treasureMap != null) return;
        this.treasureMap = transform.GetComponentInChildren<TreasureMap>();
        Debug.Log(transform.name + ": LoadTreasureMap", gameObject);
    }
    protected virtual void LoadGameManager()
    {
        if (this.gameManager != null) return;
        this.gameManager = transform.parent.GetComponent<GameManager>();
        Debug.Log(transform.name + ": LoadGameManager", gameObject);
    }
    public virtual void LoadLuckyBread()
    {
        if (this.luckyBread != null) return;
        this.luckyBread = transform.GetComponentInChildren<LuckyBread>();
        Debug.Log(transform.name + ": LoadLuckyBread", gameObject);
    }
    protected virtual void LoadGearManager()
    {
        if (this.gearManager != null) return;
        this.gearManager = transform.GetComponent<GearManager>();
        Debug.Log(transform.name + ": LoadGearManager", gameObject);
    }


}
