using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossIndicator : MonoBehaviour
{
    public Transform boss; 
    public Transform player; 
    public Camera mainCamera; 
    public RectTransform bossUI;
    public RectTransform canvasRect;
    public float UIEdgeOffset = 50f; 

    void Update()
    {
        Vector3 bossScreenPos = mainCamera.WorldToScreenPoint(boss.position);

        
        if (bossScreenPos.z > 0 && bossScreenPos.x > 0 && bossScreenPos.x < Screen.width && bossScreenPos.y > 0 && bossScreenPos.y < Screen.height)
        {
            bossUI.gameObject.SetActive(false);
            return;
        }

       
        bossUI.gameObject.SetActive(true);

        

        
        Vector3 clampedScreenPos = bossScreenPos;
        clampedScreenPos.x = Mathf.Clamp(clampedScreenPos.x, 0, Screen.width);
        clampedScreenPos.y = Mathf.Clamp(clampedScreenPos.y, 0, Screen.height);


        Vector2 anchoredPos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, clampedScreenPos, mainCamera, out anchoredPos);
        bossUI.anchoredPosition = anchoredPos;

        Vector3 direction = (boss.position - player.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        bossUI.rotation = Quaternion.Euler(0, 0, angle);
    }
}
