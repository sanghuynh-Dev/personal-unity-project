using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class NameChar : MonoBehaviourCtrl
{
    [SerializeField] protected TextMeshProUGUI textMeshProUGUI;

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadTextMeshProUGUI();
    }
    
    protected virtual void LoadTextMeshProUGUI()
    {
        if (this.textMeshProUGUI != null) return;
        this.textMeshProUGUI = transform.GetComponent<TextMeshProUGUI>();
    }

    public virtual void ChangeName(CharacterDataSO characterDataSO)
    {
        this.textMeshProUGUI.text = characterDataSO.characterName;
    }
}
