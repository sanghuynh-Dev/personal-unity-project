using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ShowText : MonoBehaviour
{
    public virtual void SetTexts(ButtonUpgradeSo buttonUpgradeSo)
    {
        foreach(Transform child in transform)
        {
            TextMeshProUGUI textMesh = child.GetComponent<TextMeshProUGUI>();
            this.CheckText(textMesh, buttonUpgradeSo);
        }
    }

    protected virtual void CheckText(TextMeshProUGUI textMesh, ButtonUpgradeSo buttonUpgradeSo)
    {
        int levelCurrent = ShopUpgradeManager.Instance.GetLevel(buttonUpgradeSo.upgradeName);
        int limitLevel = ShopUpgradeManager.Instance.MaxUpgradeLevel;
        float statLevelUp = buttonUpgradeSo.statLevelUp;
        if (textMesh.name == "Level")
        {
            if (levelCurrent >= limitLevel) textMesh.SetText($"Level: Max");
                else textMesh.SetText($"Level: Lv{levelCurrent} -> Lv{levelCurrent + 1}");
        }
        else
        {
            if (levelCurrent >= limitLevel) textMesh.SetText($"Stat: Max");
            else
            {
                float currentStat = levelCurrent * statLevelUp + 1f;
                float nextStat = (levelCurrent + 1) * statLevelUp + 1f;
                textMesh.SetText($"Stat: {currentStat}x -> {nextStat}x");
            }
        }
    }
}
