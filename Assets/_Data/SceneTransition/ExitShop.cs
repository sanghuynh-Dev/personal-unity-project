using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitShop : SceneTransition
{
    protected override void SceneTransitions()
    {
        ShopUpgradeManager.Instance.SaveData();
        SceneManager.LoadScene("Menu");
    }
}
