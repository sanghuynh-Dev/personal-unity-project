using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ModelSkillCtrl : MonoBehaviourCtrl
{
    [SerializeField] protected TextMeshProUGUI textMeshProUGUI;
    public TextMeshProUGUI TextMeshProUGUI => textMeshProUGUI;
    [SerializeField] protected Image image;
    public Image Image => image;

    protected override void OnEnable()
    {
        base.OnEnable();
        this.LoadTextMeshProUGUI();
        this.LoadSpriteRenderer();
    }

    protected override void LoadComponent()
    {
        base.LoadComponent();
        this.LoadTextMeshProUGUI();
        this.LoadSpriteRenderer();
    }
    protected virtual void LoadTextMeshProUGUI()
    {
        if (this.textMeshProUGUI != null) return;
        this.textMeshProUGUI = transform.Find("Level").GetComponent<TextMeshProUGUI>();
        Debug.Log(transform.name + ": LoadTextMeshProUGUI", gameObject);
    }

    protected virtual void LoadSpriteRenderer()
    {
        if (this.image != null) return;
        this.image = transform.Find("Model").GetComponent<Image>();
        Debug.Log(transform.name + ": LoadSpriteRenderer", gameObject);
    }

    public virtual void ChangeModel(string nameSkill)
    {
        var skillInfo = GameManager.Instance.SkillCtrl.SkillManager.GetSkillInfo(nameSkill);
        int number = skillInfo.level;
        Sprite sprite = skillInfo.sprite;
  
        this.textMeshProUGUI.SetText("Lv" + number);
        this.image.sprite = sprite;
    }

  
   
}
