using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ButtomPlay : MonoBehaviourCtrl
{
    [SerializeField] protected Button button;

    protected override void Awake()
    {
        base.Awake();
        this.AddOnClickEvent();
    }
    protected override void AddOnClickEvent()
    {
        this.button.onClick.RemoveAllListeners();
        this.button.onClick.AddListener(this.OnClick);
    }

    protected virtual void OnClick()
    {
        SceneManager.LoadScene("CharacterSelectPanel");
    }
}
