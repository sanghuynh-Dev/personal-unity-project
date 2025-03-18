using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class LevelText : BaseTMPro
{
   
    protected virtual void Update()
    {
        this.UpdateTextLevel();
    }
    
    protected virtual void UpdateTextLevel()
    {
        int levelCurrent = GameManager.Instance.Level.LevelCurrent;

        this.textMeshProUGUI.SetText("LV: " + levelCurrent);
    }
}
