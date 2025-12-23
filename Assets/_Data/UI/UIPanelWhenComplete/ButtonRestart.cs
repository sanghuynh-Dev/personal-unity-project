using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonRestart : SaveDataWhenRunCompleted
{
    protected override void Onclick()
    {
        this.SaveData();
        SceneManager.LoadScene("GameScreen");
    }
}
