using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraSwitcher : SingletonCtrl<CameraSwitcher>
{
    [SerializeField] protected VirtualCamPlayer virtualCamPlayer;
    public VirtualCamPlayer VirtualCamPlayer => virtualCamPlayer;

    [SerializeField] protected VirtualCamEnemy virtualCamEnemy;
    public VirtualCamEnemy VirtualCamEnemy => virtualCamEnemy;

    public float focusDuration = 2f;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadVirtualCamPlayer();
        this.LoadVirtualCamEnemy();
    }

    protected virtual void LoadVirtualCamPlayer()
    {
        if (this.virtualCamPlayer != null) return;
        this.virtualCamPlayer = transform.GetComponentInChildren<VirtualCamPlayer>();
        Debug.Log(transform.name + ": LoadVirtualCamPlayer", gameObject);
    }
    protected virtual void LoadVirtualCamEnemy()
    {
        if (this.virtualCamEnemy != null) return;
        this.virtualCamEnemy = transform.GetComponentInChildren<VirtualCamEnemy>();
        Debug.Log(transform.name + ": LoadVirtualCamEnemy", gameObject);
    }
    public virtual void CoroutineFocusOnEnemy()
    {
        StartCoroutine(this.FocusOnEnemyAMoment());
    }
    protected virtual IEnumerator FocusOnEnemyAMoment()
    {
        this.virtualCamPlayer.VirtualCam.Priority = 10;
        this.virtualCamEnemy.VirtualCam.Priority = 20;
        yield return new WaitForSeconds(0.05f);
        yield return new WaitForSeconds(focusDuration);
        this.virtualCamPlayer.VirtualCam.Priority = 20;
        this.virtualCamEnemy.VirtualCam.Priority = 10;
    }

    public virtual void ChangeTarget(int player, int boss)
    {
        this.virtualCamPlayer.VirtualCam.Priority = player;
        this.virtualCamEnemy.VirtualCam.Priority = boss;
    }

}
