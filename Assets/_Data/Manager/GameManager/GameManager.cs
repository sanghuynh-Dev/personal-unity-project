using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviourCtrl
{
    protected static GameManager instance;
    public static GameManager Instance => instance;

    [SerializeField] protected Level level;
    public Level Level => level;
    [SerializeField] protected SkillCtrl skillCtrl;
    public SkillCtrl SkillCtrl => skillCtrl;

    [SerializeField] protected TimerCtrl timerCtrl;
    public TimerCtrl TimerCtrl => timerCtrl;
    [SerializeField] protected CoinManager coinManager;
    public CoinManager CoinManager => coinManager;
    [SerializeField] protected GearCtrl gearCtrl;
    public GearCtrl GearCtrl => gearCtrl;
    [SerializeField] protected PointKillEnemy pointKillEnemy;
    public PointKillEnemy PointKillEnemy => pointKillEnemy;


    [SerializeField] protected bool isShow;
    public bool IsShow => isShow;
    protected override void Awake()
    {
        base.Awake();
        if (GameManager.instance != null) Debug.Log("only one singleton");
        GameManager.instance = this;
    }

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadLevel();
        this.LoadSkillCtrl();
        this.LoadTimerCtrl();
        this.LoadGearCtrl();
        this.LoadPointKillEnemy();
        this.Loadcoin();
    }
    protected virtual void LoadPointKillEnemy()
    {
        if (this.pointKillEnemy != null) return;
        this.pointKillEnemy = transform.GetComponentInChildren<PointKillEnemy>();
        Debug.Log(transform.name + ": LoadPointKillEnemy", gameObject);
    }
    protected virtual void LoadGearCtrl()
    {
        if (this.gearCtrl != null) return;
        this.gearCtrl = transform.GetComponentInChildren<GearCtrl>();
        Debug.Log(transform.name + ": LoadGearCtrl", gameObject);
    }
    protected virtual void Loadcoin()
    {
        if (this.coinManager != null) return;
        this.coinManager = transform.GetComponentInChildren<CoinManager>();
        Debug.Log(transform.name + ": Loadcoin", gameObject);
    }
    protected virtual void LoadTimerCtrl()
    {
        if (this.timerCtrl != null) return;
        this.timerCtrl = transform.GetComponentInChildren<TimerCtrl>();
        Debug.Log(transform.name + ": LoadTimerCtrl", gameObject);
    }
    protected virtual void LoadSkillCtrl()
    {
        if (this.skillCtrl != null) return;
        this.skillCtrl = transform.GetComponentInChildren<SkillCtrl>();
        Debug.Log(transform.name + ": LoadSkillCtrl", gameObject);
    }
    protected virtual void LoadLevel()
    {
        if (this.level != null) return;
        this.level = transform.GetComponentInChildren<Level>();
        Debug.Log(transform.name + ": LoadLevel", gameObject);
    }
    public virtual bool CheckIsShowDetailedInfo()
    {
        if (this.isShow == true) return true;
        return false;
    }

}
