using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SortingManager : SingletonCtrl<SortingManager>
{
    [SerializeField] protected List<SpriteRenderer> sprites = new();
    public List<SpriteRenderer> Sprites => sprites;

    public void Register(SpriteRenderer sr)
    {
        if (!this.sprites.Contains(sr)) this.sprites.Add(sr);
    }

    public void Unregister(SpriteRenderer sr)
    {
        this.sprites.Remove(sr);
    }

    protected virtual void LateUpdate()
    {
        foreach (var prefab in this.sprites)
        {
            prefab.sortingOrder = Mathf.RoundToInt(-prefab.transform.position.y * 100);
        }
    }
}
