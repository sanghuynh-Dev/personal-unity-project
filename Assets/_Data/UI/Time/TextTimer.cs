using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TextTimer : MonoBehaviourCtrl
{
    [SerializeField] protected TextMeshProUGUI tmPro;
    [SerializeField] protected string characterSplitter = ":";

    public float timer;
    public bool isActive;

    protected virtual void Update()
    {
        this.timer = GameManager.Instance.TimerCtrl.GetTime();
        this.UpdateTime();
    }

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadTextMeshProUGUI();
    }

    protected virtual void LoadTextMeshProUGUI()
    {
        if (this.tmPro != null) return;
        this.tmPro = transform.GetComponent<TextMeshProUGUI>();
        Debug.Log(transform.name + ": LoadTextMeshProUGUI", gameObject);
    }
    protected virtual void UpdateTime()
    {
        float seconds = (this.timer % 60);
        float minutes = ((int) (this.timer/60) % 60);
        float hours = (int) (this.timer / 3600);
        if (this.timer < 3600) this.tmPro.text = minutes.ToString("00") + this.characterSplitter + seconds.ToString("00");
        if (this.timer > 3600) this.tmPro.text = hours.ToString("00") + this.characterSplitter + minutes.ToString("00") + this.characterSplitter + seconds.ToString("00");
    }
}
