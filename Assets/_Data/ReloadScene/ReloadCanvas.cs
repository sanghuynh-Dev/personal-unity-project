using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ReloadCanvas : ReloadScene
{
    protected override void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        var cam = Camera.main;
        if (cam == null) return;

        var canvases = FindObjectsOfType<Canvas>();
        foreach (var c in canvases)
        {
            if (c.renderMode == RenderMode.ScreenSpaceCamera)
            {
                c.worldCamera = cam;
            }
        }
    }

}
