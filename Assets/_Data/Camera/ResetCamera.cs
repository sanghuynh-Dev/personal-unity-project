using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ResetCamera : VirtualCamAbstract
{

    protected override void Start()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    protected virtual void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Transform player = PlayerHolder.Instance.GetObj();
        if (player != null)
        {
            this.virtualCam.Follow = player.transform;
            this.virtualCam.LookAt = player.transform;
        }
    }
}
