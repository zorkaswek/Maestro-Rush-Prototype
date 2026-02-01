using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PitchDurationHint : HintObject
{
    [SerializeField] private TextMeshPro textMeshPro;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private List<Sprite> pitchSprites;
    public void SetInterval(int rootPitch, int duration)
    {
        spriteRenderer.sprite = pitchSprites[rootPitch - 1];
        switch (duration)
        {
            case 1:
                textMeshPro.text = "Sixteenth";
                break;
            case 2:
                textMeshPro.text = "Eighth";
                break;
            case 4:
                textMeshPro.text = "Quarter";
                break;
            case 8:
                textMeshPro.text = "Half";
                break;
            case 16:
                textMeshPro.text = "Whole";
                break;
            default:
                textMeshPro.text = "Unsupported Note Duration!";
                break;
        }
    }
}
