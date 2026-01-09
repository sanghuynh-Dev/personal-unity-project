using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SceneMusic : MonoBehaviourCtrl
{
    [SerializeField] protected string nameMusic;
    protected override void Start()
    {
        base.Start();
        this.PlayBGM();
    }
    protected virtual void PlayBGM()
    {
        BGMManager.Instance.Play(this.nameMusic);
    }
}
