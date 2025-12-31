using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ModelSkillCtrl : MonoBehaviourCtrl
{
    [Header ("ModelSkillCtrl")]
    [SerializeField] protected TextMeshProUGUI textMeshProUGUI;
    public TextMeshProUGUI TextMeshProUGUI => textMeshProUGUI;
    
    [SerializeField] protected Image image;
    public Image Image => image;
    [SerializeField] protected Sprite sprite;
    protected override void Start()
    {
        base.Start();
        this.LoadSprite();
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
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

    public virtual void SkillFilter(Transform skillName, SkillCode type)
    {
        if (type == SkillCode.Skills)
        {
            this.ChangeModelSkill(skillName);
        }
        else { this.ChangeModelGear(skillName); }
               
    }
    public virtual void ChangeInfo(int level, Sprite sprite)
    {
        //int number = skillInfo.level;
        //Sprite sprite = skillInfo.sprite;

        this.textMeshProUGUI.SetText("Lv" + level);
        this.image.sprite = sprite;
        this.SetSpriteAlpha(1f);
    }
    public virtual void ChangeModelSkill(Transform nameSkill)
    {
        if (nameSkill == null) Debug.LogWarning("not name");
        var skillInfo = GameManager.Instance.SkillCtrl.SkillManager.GetSkillInfo(nameSkill.name);
        this.ChangeInfo(skillInfo.level, skillInfo.sprite);
    }

    public virtual void ChangeModelGear(Transform nameSkill)
    {
        if (nameSkill == null) Debug.LogWarning("not name");
        var skillInfo = GameManager.Instance.GearCtrl.GearManager.GetSkillInfo(nameSkill.name);
        this.ChangeInfo(skillInfo.level, skillInfo.sprite);
    }
    protected virtual void LoadSprite()
    {
        this.sprite = this.image.sprite;
        this.SetSpriteAlpha(0.3f);
    }
    protected virtual void SetSpriteAlpha(float alpha)
    {
        Color color = this.image.color;
        color.a = alpha;
        this.image.color = color;
    }
   
}
