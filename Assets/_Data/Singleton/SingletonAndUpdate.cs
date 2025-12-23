using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SingletonAndUpdate<T> : BaseBehaviour where T : MonoBehaviour
{
    public static T Instance { get; private set; }

    protected override void Awake()
    {
        if (Instance == null)
        {
            Instance = this as T;
        }
    }
}