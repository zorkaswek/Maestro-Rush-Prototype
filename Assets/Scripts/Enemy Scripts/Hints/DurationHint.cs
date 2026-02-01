using TMPro;
using UnityEngine;

public class DurationHint : HintObject
{
    [SerializeField] private TextMeshPro textMeshPro;
    public void SetDuration(int duration)
    {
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



