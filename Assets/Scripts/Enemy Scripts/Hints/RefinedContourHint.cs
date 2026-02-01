using TMPro;
using UnityEngine;
using System.Collections.Generic;

public class RefinedContourHint : HintObject
{
    [SerializeField] private TextMeshPro refinedContourDisplay;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private List<Sprite> pitchSprites;

    public void SetRefinedContour(string refinedContour, int pitch)
    {
        refinedContourDisplay.text = refinedContour;
        spriteRenderer.sprite = pitchSprites[pitch - 1];
    }
}