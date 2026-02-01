using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class IntervalHint : HintObject
{
    [SerializeField] private TextMeshPro textMeshPro;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private List<Sprite> pitchSprites;
    public void SetInterval(int rootPitch, string interval)
    {
        spriteRenderer.sprite = pitchSprites[rootPitch - 1];
        textMeshPro.text = interval;
    }
}
