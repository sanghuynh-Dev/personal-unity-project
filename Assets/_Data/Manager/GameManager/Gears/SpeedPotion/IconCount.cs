using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IconCount : BaseTMProAndUpdate
{
    [SerializeField] protected SpeedPotionIcon speedPotionIcon;
    public float timeCurrent;
    public bool isEnd;
    public override void OnUpdate()
    {
        base.OnUpdate();
        this.SetText();
    }

    protected override void Start()
    {
        base.Start();
        this.timeCurrent = Mathf.Floor(GetValue() * 100f) / 100f;
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadSpeedPotionIcon();
    }
    protected virtual void LoadSpeedPotionIcon()
    {
        if (this.speedPotionIcon != null) return;
        this.speedPotionIcon = transform.parent.GetComponent<SpeedPotionIcon>();
        Debug.Log(transform.name + ": LoadSpeedPotionIcon", gameObject);
    }
    protected virtual void SetText()
    {
        this.timeCurrent = Mathf.Floor(GetValue() * 100f) / 100f;
        this.textMeshProUGUI.SetText(this.timeCurrent.ToString());
    }
    protected virtual float GetValue()
    {
        Transform gear = GameManager.Instance.GearCtrl.transform;
        foreach (Transform child in gear)
        {
            if (child.name != transform.parent.name) continue;
            bool isSpeedBoost = child.GetComponent<SpeedPotion>().isSpeedBoosting;
            this.CheckDespawn(isSpeedBoost);
            return child.GetComponent<SpeedPotion>().timeCurrent;
        }
        return 0;
    }

    protected virtual void CheckDespawn(bool condition)
    {
        if(!condition)
        {
            this.speedPotionIcon.IconDespawn.Despawn();
        }
    }
}
