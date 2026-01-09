using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ButtonShop : OnClickButtons
{
    protected override void Onclick()
    {
        SceneManager.LoadScene("ShopScene");
    }
}
