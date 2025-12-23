using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitSelectChar : SceneTransition
{
    protected override void SceneTransitions()
    {
        SceneManager.LoadScene("Menu");
    }
}
