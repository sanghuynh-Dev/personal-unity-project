using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AvatarShaking : MonoBehaviourCtrl
{
    protected static AvatarShaking instance;
    public static AvatarShaking Instance => instance;
    public float duration = 0.5f; 
    public float magnitude = 0.1f;

    private Vector3 originalPosition;
    private bool isShaking = false;

    protected override void Awake()
    {
        base.Awake();
        if (AvatarShaking.instance != null) Debug.Log("only one singleton");
        AvatarShaking.instance = this;
    }

    protected override void Start()
    {
        base.Start();
        originalPosition = transform.localPosition;
    }

    protected virtual void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            TriggerShake();
        }
    }
    public void TriggerShake()
    {
        if (!isShaking)
        {
            StartCoroutine(Shake());
        }
    }

    private IEnumerator Shake()
    {
        isShaking = true;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;

            transform.localPosition = new Vector3(originalPosition.x + x, originalPosition.y + y, originalPosition.z);

            elapsed += Time.deltaTime;
            yield return null; 
        }

        transform.localPosition = originalPosition;
        isShaking = false;
    }
}
