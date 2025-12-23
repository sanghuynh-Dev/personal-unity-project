using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public abstract class ReloadScene : MonoBehaviourCtrl
{
    protected override void Start()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    protected abstract void OnSceneLoaded(Scene scene, LoadSceneMode mode);
   
}
