using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIScrollMagicCtrl : MonoBehaviourCtrl
{
    protected static UIScrollMagicCtrl instance;
    public static UIScrollMagicCtrl Instance => instance;
    [SerializeField] protected UIPanelBackGroundCtrl uIPanelBackGroundCtrl;
    public UIPanelBackGroundCtrl UIPanelBackGroundCtrl => uIPanelBackGroundCtrl;
    [SerializeField] protected MagicSkillScrollPanel magicSkillScrollPanel;
    public MagicSkillScrollPanel MagicSkillScrollPanel => magicSkillScrollPanel;
    [SerializeField] protected CanvasGroup canvasGroup;
    public CanvasGroup CanvasGroup => canvasGroup;
    [SerializeField] protected ScrollAnimation scrollAnimation;
    public ScrollAnimation ScrollAnimation => scrollAnimation;

    protected override void Awake()
    {
        base.Awake();
        if (UIScrollMagicCtrl.instance != null) Debug.Log("only one singleton");
        UIScrollMagicCtrl.instance = this;
    }

    protected override void Start()
    {
        base.Start();
        this.DisableChild();
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadMagicSkillScrollPanel();
        this.LoadScrollAnimation();
        this.LoadUIPanelBackGroundCtrl();
        this.LoadCanvasGroup();
    }
    protected virtual void LoadCanvasGroup()
    {
        if (this.canvasGroup != null) return;
        this.canvasGroup = transform.GetComponent<CanvasGroup>();
        Debug.Log(transform.name + ": LoadCanvasGroup", gameObject);
    }
    protected virtual void LoadUIPanelBackGroundCtrl()
    {
        if (this.uIPanelBackGroundCtrl != null) return;
        this.uIPanelBackGroundCtrl = transform.parent.GetComponent<UIPanelBackGroundCtrl>();
        Debug.Log(transform.name + "LoadUIPanelBackGroundCtrl", gameObject);
    }
    protected virtual void LoadScrollAnimation()
    {
        if (this.scrollAnimation != null) return;
        this.scrollAnimation = transform.GetComponentInChildren<ScrollAnimation>();
        Debug.Log(transform.name + ": LoadScrollAnimation", gameObject);
    }
    protected virtual void LoadMagicSkillScrollPanel()
    {
        if (this.magicSkillScrollPanel != null) return;
        this.magicSkillScrollPanel = transform.GetComponentInChildren<MagicSkillScrollPanel>();
        Debug.Log(transform.name + ": LoadMagicSkillScrollPanel", gameObject);
    }

    public virtual void DisableChild()
    {
        Time.timeScale = 1;
        this.uIPanelBackGroundCtrl.SetActiveBackGround(false);
        this.ScrollAnimation.ResetPosition();
        this.magicSkillScrollPanel.OpenAndClosePanel(false);
        this.CustomGroupCanvas(0, false);
    }
    public virtual void EnableChild()
    {
        Debug.LogWarning(transform.name);
        Time.timeScale = 0;
        this.uIPanelBackGroundCtrl.SetActiveBackGround(true);
        this.ScrollAnimation.CallCoroutine();

        this.CustomGroupCanvas(1, true);
    }

    protected virtual void CustomGroupCanvas(int index , bool condition)
    {
        this.canvasGroup.alpha = index;
        this.canvasGroup.blocksRaycasts = condition;
        this.canvasGroup.interactable = condition;
    }
}
