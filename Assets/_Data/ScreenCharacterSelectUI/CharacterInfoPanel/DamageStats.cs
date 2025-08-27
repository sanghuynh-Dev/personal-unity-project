using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageStats : CharacterStats
{
    public override void UpdateStats(float stats)
    {
        this.slider.value = stats / 10f;
        this.textMeshProUGUI.text = (stats / 10f).ToString();
    }
}
