using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PauseManager : SingletonCtrl<PauseManager>
{
    public int pausecount = 0;
    public virtual void PauseGame()
    {
        this.pausecount++;
        this.UpdateTimeScale();
    }
    public virtual void UnPauseGame()
    {
        this.pausecount = Mathf.Max(0, this.pausecount - 1) ;
        this.UpdateTimeScale();
    }

    protected virtual void UpdateTimeScale()
    {
        Time.timeScale = (pausecount > 0) ? 0f : 1f;
    }
}
