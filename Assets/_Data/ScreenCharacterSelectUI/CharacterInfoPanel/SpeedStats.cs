using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpeedStats : CharacterStats
{
    public override void UpdateStats(float stats)
    {
        this.slider.value = stats / 5f;
        this.textMeshProUGUI.text = (stats / 5f).ToString();
    }
}
