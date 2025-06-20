using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExperienceSpawnPos : MonoBehaviourCtrl
{
    public float duration = 0.5f;

    private Vector3 originalPosition;
    private bool isSpawn = false;

    protected override void OnEnable()
    {
        base.OnEnable();
        this.originalPosition = transform.parent.position;
    }

    protected virtual void Update()
    {
        this.ActivateSpawnMovement();
    }
    public void ActivateSpawnMovement()
    {
        if (!this.isSpawn)
        {
            StartCoroutine(this.MoveWhenSpawn());
        }
    }
    private IEnumerator MoveWhenSpawn()
    {
        isSpawn = true;
        float elapsed = 0f;
        Vector3 PosToSpawn = this.GetPos();
        Vector3 currentPos = Vector3.zero;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float percent = elapsed / duration;
            currentPos = Vector3.Lerp(this.originalPosition, PosToSpawn, percent);
            transform.parent.position = currentPos;

            yield return null;
        }

        transform.parent.position = currentPos;
    }

    public virtual void canMove()
    {
        this.isSpawn = false;
    }
    protected virtual Vector3 GetPos()
    {
        float x = Random.Range(-2f, 2f);
        float y = Random.Range(-2f, 2f);

        Vector3 newPos = new Vector3(originalPosition.x + x, originalPosition.y + y, originalPosition.z);
        return newPos;
    }
}
