using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ButtonPlay : OnClickButtons
{
    protected override void Onclick()
    {
        SceneManager.LoadScene("CharacterSelectPanel");
    }
}
