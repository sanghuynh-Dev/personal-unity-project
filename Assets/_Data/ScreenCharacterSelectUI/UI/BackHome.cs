using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BackHome : OnClickButtons
{
    protected override void Onclick()
    {
        SceneManager.LoadScene("Menu");
    }
}
