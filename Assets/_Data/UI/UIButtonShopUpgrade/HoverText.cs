using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HoverText : HoverButton
{
    [SerializeField] protected TextMeshProUGUI textMeshProUGUI;
    public TextMeshProUGUI TextMeshProUGUI => textMeshProUGUI;
    [SerializeField] protected Color vertexColorStart;
    [SerializeField] protected Color vertexColorEnd;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadTextMeshProUGUI();
    }
    protected virtual void LoadTextMeshProUGUI()
    {
        if (this.textMeshProUGUI != null) return;
        this.textMeshProUGUI = transform.GetComponent<TextMeshProUGUI>();
        Debug.Log(transform.name + ": LoadTextMeshProUGUI", gameObject);
    }
    protected override void OnHover()
    {
        this.textMeshProUGUI.color = this.vertexColorStart;
    }
    protected override void ExitHover()
    {
        this.textMeshProUGUI.color = this.vertexColorEnd;
    }
}
