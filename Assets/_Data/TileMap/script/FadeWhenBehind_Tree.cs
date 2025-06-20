using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FadeWhenBehind_Tree : FadeWhenBehind
{
    private HashSet<TriggerPart> activeParts = new HashSet<TriggerPart>();
    [SerializeField] protected List<SpriteRenderer> sprite;

    protected override void Start()
    {
        base.Start();
        this.SetOriginalAlpha();
    }

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadSprites();
    }

    public void RegisterTriggerEnter(TriggerPart part)
    {
        if (activeParts.Add(part) && activeParts.Count == 1)
        {
            StopAllCoroutines();
            StartCoroutine(FadeToAlpha(fadeAlpha));
        }
    }

    public void RegisterTriggerExit(TriggerPart part)
    {
        if (activeParts.Remove(part) && activeParts.Count == 0)
        {
            StopAllCoroutines();
            StartCoroutine(FadeToAlpha(originalAlpha));
        }
    }
    protected virtual void LoadSprites()
    {
        Transform obj = transform.Find("SpriteTree");

        if (this.sprite.Count != 0) return;
        foreach(Transform child in obj)
        {
            if (child.name == "Shadow") continue;
            SpriteRenderer _sprite = child.GetComponent<SpriteRenderer>();
            this.sprite.Add(_sprite);
        }
    }
   
    protected virtual void SetOriginalAlpha()
    {
        this.originalAlpha = 1f;
    }
    protected override IEnumerator FadeToAlpha(float targetAlpha)
    {
        List<Color> startColors = new List<Color>();
        List<Color> endColors = new List<Color>();
        foreach (SpriteRenderer child in this.sprite)
        {
            Color startColor = child.color;
            Color endColor = new Color(child.color.r, child.color.g, child.color.b, targetAlpha);
            startColors.Add(startColor);
            endColors.Add(endColor);
        }
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime * fadeSpeed;

            for (int i = 0; i < this.sprite.Count; i++)
            {
                if (this.sprite[i] == null) continue;
                this.sprite[i].color = Color.Lerp(startColors[i], endColors[i], t);
            }
            yield return null;
        }
    }
}
