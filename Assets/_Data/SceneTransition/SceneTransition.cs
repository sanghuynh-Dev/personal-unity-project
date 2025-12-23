using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class SceneTransition : MonoBehaviourCtrl
{
    protected override void Start()
    {
        base.Start();
        InputManager.Instance.EscapeEvent += SceneTransitions;
    }
    protected override void OnDisable()
    {
        base.OnEnable();
        InputManager.Instance.EscapeEvent -= SceneTransitions;
    }
    protected abstract void SceneTransitions();
    
}
