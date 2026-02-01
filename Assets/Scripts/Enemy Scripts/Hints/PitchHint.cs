using UnityEngine;
using System.Collections.Generic;

public class PitchHint : HintObject
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private List<Sprite> pitchSprites;

    public void SetPitch(int pitch)
    {
        spriteRenderer.sprite = pitchSprites[pitch - 1];
    }
}
