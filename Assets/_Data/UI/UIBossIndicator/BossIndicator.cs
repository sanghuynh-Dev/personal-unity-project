using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossIndicator : IndicatorArrowCtrlAbstract
{
    public RectTransform arrowUI;     
    public float minDistance = 5f;
    public float edgeOffset;
    public Transform itemPos;
    //public Transform playerTransform;

    protected override void OnEnable()
    {
        base.OnEnable();
        this.LoadIndicatorArrowCtrl();
    }
    void Update()
    {
        this.RotateIndicatorArrow();
    }

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadArrowUI();
    }

    protected virtual void LoadArrowUI()
    {
        if (this.arrowUI != null) return;
        this.arrowUI = (RectTransform)transform.Find("Model");
        Debug.Log(transform.name + ": LoadArrowUI", gameObject);
    }
    protected virtual void RotateIndicatorArrow()
    {
        Camera mainCamera = this.indicatorArrowCtrl.mainCamera;
        float uiHeight = mainCamera.pixelHeight;
        float uiWidth = mainCamera.pixelWidth;
        Vector3 screenCenter = new Vector3(uiWidth / 2f, uiHeight / 2f, 0);
        Vector3 bossScreenPoint = mainCamera.WorldToScreenPoint(this.itemPos.position);
        Vector3 direction = (bossScreenPoint - screenCenter).normalized;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        arrowUI.rotation = Quaternion.Euler(0, 0, angle);

        float edgeX = (direction.x > 0) ? (uiWidth - edgeOffset) : edgeOffset;
        float edgeY = (direction.y > 0) ? (uiHeight - edgeOffset) : edgeOffset;

        float slope = direction.y / direction.x;
        float yAtEdgeX = screenCenter.y + slope * (edgeX - screenCenter.x);
        float xAtEdgeY = screenCenter.x + (edgeY - screenCenter.y) / slope;

        Vector3 clampedPosition;
        if (yAtEdgeX >= edgeOffset && yAtEdgeX <= uiHeight - edgeOffset)
        {
            clampedPosition = new Vector3(edgeX, yAtEdgeX, 0);
        }
        else
        {
            clampedPosition = new Vector3(xAtEdgeY, edgeY, 0);
        }

        RectTransformUtility.ScreenPointToLocalPointInRectangle(arrowUI.parent as RectTransform, clampedPosition, mainCamera, out Vector2 localPoint);
        arrowUI.localPosition = localPoint;
    }

    public virtual void GetItemPos(Transform item)
    {
        this.itemPos = item;
    }

}
